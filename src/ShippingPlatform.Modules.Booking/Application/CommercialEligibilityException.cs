namespace ShippingPlatform.Modules.Booking.Application;

public sealed class CommercialEligibilityException(
    AgreementEligibilityStatus status,
    string message) : Exception(message)
{
    public AgreementEligibilityStatus Status { get; } = status;
}
