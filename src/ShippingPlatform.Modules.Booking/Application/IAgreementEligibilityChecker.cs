namespace ShippingPlatform.Modules.Booking.Application;

public interface IAgreementEligibilityChecker
{
    Task<AgreementEligibilityResult> CheckAsync(
        string customerId,
        string agreementId,
        string origin,
        string destination,
        string requestedVoyageId,
        CancellationToken cancellationToken);
}
