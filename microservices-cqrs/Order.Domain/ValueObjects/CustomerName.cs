using ECom.Domain.Exceptions;

namespace ECom.Domain.ValueObjects;

public class CustomerName : ValueObject
{
    public string Value { get; }

    private CustomerName() { } // EF

    public CustomerName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Customer name is required");

        if (value.Length < 3)
            throw new DomainException("Customer name must be at least 3 characters");

        Value = value;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString()
        => Value;
}
