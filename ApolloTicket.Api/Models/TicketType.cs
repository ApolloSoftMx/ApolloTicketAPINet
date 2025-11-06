using System.Net.Sockets;

namespace ApolloTicket.Api.Models
{
    public class TicketType
    {
        public long Id { get; set; }
        public long EventId { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int Sold { get; set; } = 0;
        public string? Status { get; set; } = "active";
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int QuantitySold { get; internal set; }
        public int QuantityTotal { get; internal set; }

        // Relaciones
        public Event? Event { get; set; }
        public ICollection<Ticket>? Tickets { get; set; }
        public string? Currency { get; internal set; }
    }
}
