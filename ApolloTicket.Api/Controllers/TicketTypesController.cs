using ApolloTicket.Api.Data;
using ApolloTicket.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApolloTicketAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketTypesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TicketTypesController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET: api/tickettypes
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<TicketType>>> GetTicketTypes()
        {
            var ticketTypes = await _context.TicketTypes
                .Include(t => t.Event)
                .ToListAsync();

            return Ok(ticketTypes);
        }

        // ✅ GET: api/tickettypes/5
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<TicketType>> GetTicketType(int id)
        {
            var ticketType = await _context.TicketTypes
                .Include(t => t.Event)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticketType == null)
                return NotFound();

            return Ok(ticketType);
        }

        // ✅ GET: api/tickettypes/byEvent/3
        [HttpGet("byEvent/{eventId}")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<TicketType>>> GetTicketTypesByEvent(int eventId)
        {
            var ticketTypes = await _context.TicketTypes
                .Where(t => t.EventId == eventId)
                .Include(t => t.Event)
                .ToListAsync();

            return Ok(ticketTypes);
        }

        // ✅ POST: api/tickettypes
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<TicketType>> CreateTicketType(TicketType ticketType)
        {
            // Validar que el evento exista
            var eventExists = await _context.Events.AnyAsync(e => e.Id == ticketType.EventId);
            if (!eventExists)
                return BadRequest($"El evento con ID {ticketType.EventId} no existe.");

            _context.TicketTypes.Add(ticketType);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTicketType), new { id = ticketType.Id }, ticketType);
        }

        // ✅ PUT: api/tickettypes/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateTicketType(int id, TicketType ticketType)
        {
            if (id != ticketType.Id)
                return BadRequest("El ID del tipo de boleto no coincide.");

            var exists = await _context.TicketTypes.AnyAsync(t => t.Id == id);
            if (!exists)
                return NotFound();

            _context.Entry(ticketType).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ✅ DELETE: api/tickettypes/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteTicketType(int id)
        {
            var ticketType = await _context.TicketTypes.FindAsync(id);
            if (ticketType == null)
                return NotFound();

            _context.TicketTypes.Remove(ticketType);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
