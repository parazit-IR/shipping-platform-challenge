namespace ShippingPlatform.Modules.Booking.Domain;

public sealed record BookingId
{
    public string Value { get; }

    private BookingId(string value)
    {
        Value = value;
    }

    public static BookingId New() => new(Guid.NewGuid().ToString("N"));

    public static BookingId Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException("BookingId is required.");
        }

        return new BookingId(value.Trim());
    }

    public override string ToString() => Value;
}
