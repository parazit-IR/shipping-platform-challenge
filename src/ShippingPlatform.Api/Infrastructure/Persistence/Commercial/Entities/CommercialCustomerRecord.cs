namespace ShippingPlatform.Api.Infrastructure.Persistence.Commercial.Entities;

public sealed class CommercialCustomerRecord
{
    public required string CustomerId { get; init; }

    public required string DisplayName { get; init; }
}
