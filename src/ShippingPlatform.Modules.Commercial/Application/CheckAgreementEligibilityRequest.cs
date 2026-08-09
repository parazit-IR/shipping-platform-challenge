namespace ShippingPlatform.Modules.Commercial.Application;

public sealed record CheckAgreementEligibilityRequest(
    string CustomerId,
    string AgreementId,
    string Origin,
    string Destination,
    string RequestedVoyageId);
