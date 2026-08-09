namespace ShippingPlatform.Modules.Booking.Domain;

public sealed record Origin
{
    public string Value { get; }

    private Origin(string value)
    {
        Value = value;
    }

    public static Origin Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException("Origin is required.");
        }

        return new Origin(value.Trim());
    }

    public override string ToString() => Value;
}
