namespace ShippingPlatform.Modules.Booking.Domain;

public sealed record Destination
{
    public string Value { get; }

    private Destination(string value)
    {
        Value = value;
    }

    public static Destination Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException("Destination is required.");
        }

        return new Destination(value.Trim());
    }

    public override string ToString() => Value;
}
