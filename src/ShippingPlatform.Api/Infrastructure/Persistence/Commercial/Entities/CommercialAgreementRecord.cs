namespace ShippingPlatform.Api.Infrastructure.Persistence.Commercial.Entities;

public sealed class CommercialAgreementRecord
{
    public required string AgreementId { get; init; }

    public required string CustomerId { get; init; }

    public bool IsActive { get; init; }
}
