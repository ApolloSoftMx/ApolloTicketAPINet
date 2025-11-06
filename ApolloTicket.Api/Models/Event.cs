using System.Net.Sockets;

namespace ApolloTicket.Api.Models
{
    public class Event
    {
        public long Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public long VenueId { get; set; }
        public string Status { get; set; } = "draft";
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Relaciones
        public Venue? Venue { get; set; }
        public ICollection<TicketType>? TicketTypes { get; set; }
    }
}
