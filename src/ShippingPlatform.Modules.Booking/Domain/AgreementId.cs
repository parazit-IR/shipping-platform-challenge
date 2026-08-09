namespace ShippingPlatform.Modules.Booking.Domain;

public sealed record AgreementId
{
    public string Value { get; }

    private AgreementId(string value)
    {
        Value = value;
    }

    public static AgreementId Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException("AgreementId is required.");
        }

        return new AgreementId(value.Trim());
    }

    public override string ToString() => Value;
}
