namespace ShippingPlatform.Modules.Commercial.Domain;

public sealed record CommercialAgreementSnapshot(
    string AgreementId,
    string CustomerId,
    bool IsActive);
