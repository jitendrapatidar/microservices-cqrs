using ECom.Domain.Exceptions;
using ECom.Domain.ValueObjects;

namespace ECom.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; }

    public CustomerName CustomerName { get; private set; }

    public Money TotalPrice { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private Order() { } // EF

    public Order(CustomerName customerName, Money totalPrice)
    {
        Id = Guid.NewGuid();
        CustomerName = customerName;
        TotalPrice = totalPrice;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdatePrice(Money money)
    {
        TotalPrice = money ?? throw new DomainException("Money cannot be null");
    }
}
