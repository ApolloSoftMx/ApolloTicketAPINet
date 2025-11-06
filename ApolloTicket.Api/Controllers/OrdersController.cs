using ApolloTicket.Api.Data;
using ApolloTicket.Api.Dtos;
using ApolloTicket.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QRCoder;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace BoleteraApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public OrderController(AppDbContext context, IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _config = config;
        }

        // 🔹 POST api/order (crear orden)
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value
                    ?? User.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value;

            var user = await _context.Users.FindAsync(userId);
            if (user == null) return Unauthorized();

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var ticketType = await _context.TicketTypes
                    .FirstOrDefaultAsync(t => t.Id == dto.TicketTypeId);

                if (ticketType == null)
                    return NotFound("Tipo de ticket no encontrado.");

                if (ticketType.QuantitySold + dto.Quantity > ticketType.QuantityTotal)
                    return BadRequest("No hay suficientes boletos disponibles.");

                // Calcular subtotal y descuento
                var subtotal = ticketType.Price * dto.Quantity;
                decimal discountAmount = 0;

                DiscountCode? discount = null;
                if (!string.IsNullOrEmpty(dto.DiscountCode))
                {
                    discount = await _context.DiscountCodes
                        .FirstOrDefaultAsync(c => c.Code == dto.DiscountCode && c.Active &&
                            (c.ExpiresAt == null || c.ExpiresAt > DateTime.UtcNow));

                    if (discount == null)
                        return BadRequest("Código inválido o expirado.");

                    if (discount.Used >= discount.MaxUses)
                        return BadRequest("El código ya fue usado el máximo de veces.");

                    discountAmount = discount.Type == "percentage"
                        ? subtotal * (discount.Value / 100)
                        : discount.Value;

                    discount.Used++;
                    _context.DiscountCodes.Update(discount);
                }

                var total = Math.Max(subtotal - discountAmount, 0);

                var order = new Order
                {
                    UserId = user.Id,
                    Total = total,
                    Currency = ticketType.Currency ?? "MXN",
                    Status = "pending",
                    DiscountCodeId = discount?.Id,
                    DiscountAmount = discountAmount
                };
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // Crear tickets
                var tickets = new List<Ticket>();
                for (int i = 0; i < dto.Quantity; i++)
                {
                    string code;
                    do
                    {
                        code = Guid.NewGuid().ToString("N")[..10].ToUpper();
                    } while (await _context.Tickets.AnyAsync(t => t.Code == code));

                    tickets.Add(new Ticket
                    {
                        TicketTypeId = ticketType.Id,
                        OrderId = order.Id,
                        Code = code,
                        Status = "reserved",
                        ReservedUntil = DateTime.UtcNow.AddMinutes(15)
                    });
                }

                _context.Tickets.AddRange(tickets);
                ticketType.QuantitySold += dto.Quantity;

                await _context.SaveChangesAsync();

                // Ejecutar pago
                var payResp = await Pay(order, user);

                await transaction.CommitAsync();

                return Ok(new
                {
                    message = "Orden creada correctamente",
                    order,
                    tickets,
                    pay = payResp
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
