namespace ApolloTicket.Api.Dtos
{
    public class CreateOrderDto
    {
        public int TicketTypeId { get; set; }
        public int Quantity { get; set; }
        public string? DiscountCode { get; set; }
    }
}