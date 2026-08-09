using Microsoft.EntityFrameworkCore;
using ShippingPlatform.Api.Infrastructure.Persistence.Commercial.Entities;
using ShippingPlatform.Modules.Commercial.Application;
using ShippingPlatform.Modules.Commercial.Domain;

namespace ShippingPlatform.Api.Infrastructure.Persistence.Commercial;

public sealed class CommercialRelationshipReader(CommercialDbContext dbContext) : ICommercialRelationshipReader
{
    public Task<bool> CustomerExistsAsync(string customerId, CancellationToken cancellationToken)
    {
        return dbContext.CommercialCustomers.AnyAsync(x => x.CustomerId == customerId, cancellationToken);
    }

    public async Task<CommercialAgreementSnapshot?> GetAgreementAsync(string agreementId, CancellationToken cancellationToken)
    {
        var agreement = await dbContext.CommercialAgreements
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.AgreementId == agreementId, cancellationToken);

        return agreement is null
            ? null
            : new CommercialAgreementSnapshot(
                agreement.AgreementId,
                agreement.CustomerId,
                agreement.IsActive);
    }
}
