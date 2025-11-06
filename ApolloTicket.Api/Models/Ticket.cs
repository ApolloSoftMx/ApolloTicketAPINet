namespace ApolloTicket.Api.Models
{
    public class Ticket
    {
        public long Id { get; set; }
        public long TicketTypeId { get; set; }
        public long? OrderId { get; set; }
        public string Code { get; set; } = null!;
        public bool IsUsed { get; set; } = false;
        public DateTime? Used_At { get; set; }
        public DateTime? Created_At { get; set; }
        public DateTime? Updated_At { get; set; }

        // Relaciones
        public TicketType? TicketType { get; set; }
        public Order? Order { get; set; }
        public string Status { get; internal set; }
        public DateTime ReservedUntil { get; internal set; }
    }
}
