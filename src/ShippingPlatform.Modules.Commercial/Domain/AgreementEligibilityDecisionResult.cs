namespace ShippingPlatform.Modules.Commercial.Domain;

public sealed record AgreementEligibilityDecisionResult(AgreementEligibilityDecisionStatus Status)
{
    public static AgreementEligibilityDecisionResult Eligible() =>
        new(AgreementEligibilityDecisionStatus.Eligible);
}
