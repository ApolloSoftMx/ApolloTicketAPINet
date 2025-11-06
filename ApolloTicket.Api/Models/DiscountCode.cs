namespace ApolloTicket.Api.Models
{
    public class DiscountCode
    {
        public long Id { get; set; }
        public string Code { get; set; } = null!;
        public decimal DiscountPercent { get; set; }
        public int? UsageLimit { get; set; }
        public int UsedCount { get; set; } = 0;
        public DateTime? ExpirationDate { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool Active { get; internal set; }
        public DateTime ExpiresAt { get; internal set; }
        public int MaxUses { get; internal set; }
        public int Used { get; internal set; }
        public string Type { get; internal set; }
        public decimal Value { get; internal set; }

        // Relaciones
        public ICollection<Order>? Orders { get; set; }
    }
}
