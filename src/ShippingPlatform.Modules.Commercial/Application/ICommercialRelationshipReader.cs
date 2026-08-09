using ShippingPlatform.Modules.Commercial.Domain;

namespace ShippingPlatform.Modules.Commercial.Application;

public interface ICommercialRelationshipReader
{
    Task<bool> CustomerExistsAsync(string customerId, CancellationToken cancellationToken);

    Task<CommercialAgreementSnapshot?> GetAgreementAsync(string agreementId, CancellationToken cancellationToken);
}
