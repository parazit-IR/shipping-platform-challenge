namespace ShippingPlatform.Modules.Booking.Domain;

public sealed record RequestedVoyageId
{
    public string Value { get; }

    private RequestedVoyageId(string value)
    {
        Value = value;
    }

    public static RequestedVoyageId Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException("RequestedVoyageId is required.");
        }

        return new RequestedVoyageId(value.Trim());
    }

    public override string ToString() => Value;
}
