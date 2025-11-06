namespace ApolloTicket.Api.Models
{
    public class Venue
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public int? Capacity { get; set; }
        public string? Status { get; set; } = "active";
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Relaciones
        public ICollection<Event>? Events { get; set; }
    }
}
