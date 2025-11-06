namespace ApolloTicket.Api.Models
{
    public class Order
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public decimal Total { get; set; }
        public string? PaymentStatus { get; set; } = "pending";
        public string? PaymentMethod { get; set; }
        public DateTime? Paid_At { get; set; }
        public DateTime? Created_At { get; set; }
        public DateTime? Updated_At { get; set; }

        // Relaciones
        public User? User { get; set; }
        public ICollection<Ticket>? Tickets { get; set; }
        public ICollection<DiscountCode>? DiscountCodes { get; set; }
        public string Currency { get; internal set; }
        public string Status { get; internal set; }
        public long? DiscountCodeId { get; internal set; }
        public decimal DiscountAmount { get; internal set; }
    }
}
