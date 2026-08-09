using Microsoft.Extensions.Logging;
using ShippingPlatform.Modules.Commercial.Domain;

namespace ShippingPlatform.Modules.Commercial.Application;

public sealed class AgreementEligibilityService(
    ICommercialRelationshipReader commercialRelationshipReader,
    ILogger<AgreementEligibilityService> logger) : IAgreementEligibilityService
{
    public async Task<AgreementEligibilityResult> CheckAsync(
        CheckAgreementEligibilityRequest request,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Checking Commercial eligibility for Customer {CustomerId} and Agreement {AgreementId}",
            request.CustomerId,
            request.AgreementId);

        var customerExists = await commercialRelationshipReader.CustomerExistsAsync(
            request.CustomerId,
            cancellationToken);

        if (!customerExists)
        {
            return new AgreementEligibilityResult(AgreementEligibilityStatus.CustomerNotFound);
        }

        var agreement = await commercialRelationshipReader.GetAgreementAsync(
            request.AgreementId,
            cancellationToken);

        var decision = AgreementEligibilityDecision.Evaluate(request.CustomerId, agreement);

        return new AgreementEligibilityResult(
            decision.Status switch
            {
                AgreementEligibilityDecisionStatus.Eligible => AgreementEligibilityStatus.Eligible,
                AgreementEligibilityDecisionStatus.AgreementNotFound => AgreementEligibilityStatus.AgreementNotFound,
                AgreementEligibilityDecisionStatus.AgreementInactive => AgreementEligibilityStatus.AgreementInactive,
                _ => AgreementEligibilityStatus.AgreementIneligible
            });
    }
}
