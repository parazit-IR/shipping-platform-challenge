namespace ShippingPlatform.Modules.Commercial.Application;

public interface IAgreementEligibilityService
{
    Task<AgreementEligibilityResult> CheckAsync(
        CheckAgreementEligibilityRequest request,
        CancellationToken cancellationToken);
}
