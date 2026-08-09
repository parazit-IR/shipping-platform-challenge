namespace ShippingPlatform.Modules.Commercial.Application;

public sealed record AgreementEligibilityResult(AgreementEligibilityStatus Status)
{
    public static AgreementEligibilityResult Eligible() => new(AgreementEligibilityStatus.Eligible);

    public bool IsEligible => Status == AgreementEligibilityStatus.Eligible;
}
