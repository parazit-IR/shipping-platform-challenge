namespace ShippingPlatform.Modules.Commercial.Domain;

public static class AgreementEligibilityDecision
{
    public static AgreementEligibilityDecisionResult Evaluate(
        string requestedCustomerId,
        CommercialAgreementSnapshot? agreement)
    {
        if (agreement is null)
        {
            return new AgreementEligibilityDecisionResult(AgreementEligibilityDecisionStatus.AgreementNotFound);
        }

        if (!agreement.IsActive)
        {
            return new AgreementEligibilityDecisionResult(AgreementEligibilityDecisionStatus.AgreementInactive);
        }

        if (!string.Equals(agreement.CustomerId, requestedCustomerId, StringComparison.Ordinal))
        {
            return new AgreementEligibilityDecisionResult(AgreementEligibilityDecisionStatus.AgreementIneligible);
        }

        return AgreementEligibilityDecisionResult.Eligible();
    }
}
