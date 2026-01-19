namespace ECom.Contracts.IntegrationEvents;

public class OrderCreatedIntegrationEvent
{
    public Guid OrderId { get; set; }
    public string CustomerName { get; set; } = default!;
    public decimal TotalAmount { get; set; }
}
