namespace ECom.Application.Queries.DTO;

public class OrderDto
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; } = default!;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
}
