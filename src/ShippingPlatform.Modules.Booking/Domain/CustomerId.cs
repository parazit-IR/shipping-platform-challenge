namespace ShippingPlatform.Modules.Booking.Domain;

public sealed record CustomerId
{
    public string Value { get; }

    private CustomerId(string value)
    {
        Value = value;
    }

    public static CustomerId Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException("CustomerId is required.");
        }

        return new CustomerId(value.Trim());
    }

    public override string ToString() => Value;
}
