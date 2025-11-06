using ApolloTicket.Api.Data;
using ApolloTicket.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApolloTicketAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EventsController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET: api/events
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Event>>> GetEvents()
        {
            // Incluimos Venue para traer el nombre del recinto
            var events = await _context.Events
                .Include(e => e.Venue)
                .ToListAsync();

            return Ok(events);
        }

        // ✅ GET: api/events/5
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Event>> GetEvent(int id)
        {
            var evt = await _context.Events
                .Include(e => e.Venue)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (evt == null)
                return NotFound();

            return Ok(evt);
        }

        // ✅ POST: api/events
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Event>> CreateEvent(Event evt)
        {
            // Validar que el Venue exista
            var venueExists = await _context.Venues.AnyAsync(v => v.Id == evt.VenueId);
            if (!venueExists)
                return BadRequest($"El venue con ID {evt.VenueId} no existe.");

            _context.Events.Add(evt);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEvent), new { id = evt.Id }, evt);
        }

        // ✅ PUT: api/events/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateEvent(int id, Event evt)
        {
            if (id != evt.Id)
                return BadRequest("El ID del evento no coincide.");

            var exists = await _context.Events.AnyAsync(e => e.Id == id);
            if (!exists)
                return NotFound();

            _context.Entry(evt).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ✅ DELETE: api/events/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var evt = await _context.Events.FindAsync(id);
            if (evt == null)
                return NotFound();

            _context.Events.Remove(evt);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ✅ Extra: obtener eventos por venue
        [HttpGet("byVenue/{venueId}")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Event>>> GetEventsByVenue(int venueId)
        {
            var events = await _context.Events
                .Where(e => e.VenueId == venueId)
                .Include(e => e.Venue)
                .ToListAsync();

            return Ok(events);
        }
    }
}
