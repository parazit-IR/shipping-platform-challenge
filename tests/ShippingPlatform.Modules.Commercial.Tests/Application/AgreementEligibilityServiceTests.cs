using Microsoft.Extensions.Logging.Abstractions;
using ShippingPlatform.Modules.Commercial.Application;
using ShippingPlatform.Modules.Commercial.Domain;

namespace ShippingPlatform.Modules.Commercial.Tests.Application;

public sealed class AgreementEligibilityServiceTests
{
    [Fact]
    public async Task CheckAsync_ReturnsAgreementInactive_WhenAgreementIsInactive()
    {
        var service = new AgreementEligibilityService(
            new StubCommercialRelationshipReader(
                customerExists: true,
                agreement: new CommercialAgreementSnapshot("agreement-1", "customer-1", false)),
            NullLogger<AgreementEligibilityService>.Instance);

        var result = await service.CheckAsync(
            new CheckAgreementEligibilityRequest(
                "customer-1",
                "agreement-1",
                "Bandar Abbas",
                "Hamburg",
                "voyage-1"),
            CancellationToken.None);

        Assert.Equal(AgreementEligibilityStatus.AgreementInactive, result.Status);
    }

    [Fact]
    public async Task CheckAsync_ReturnsAgreementIneligible_WhenAgreementBelongsToAnotherCustomer()
    {
        var service = new AgreementEligibilityService(
            new StubCommercialRelationshipReader(
                customerExists: true,
                agreement: new CommercialAgreementSnapshot("agreement-1", "customer-2", true)),
            NullLogger<AgreementEligibilityService>.Instance);

        var result = await service.CheckAsync(
            new CheckAgreementEligibilityRequest(
                "customer-1",
                "agreement-1",
                "Bandar Abbas",
                "Hamburg",
                "voyage-1"),
            CancellationToken.None);

        Assert.Equal(AgreementEligibilityStatus.AgreementIneligible, result.Status);
    }

    private sealed class StubCommercialRelationshipReader(
        bool customerExists,
        CommercialAgreementSnapshot? agreement) : ICommercialRelationshipReader
    {
        public Task<bool> CustomerExistsAsync(string customerId, CancellationToken cancellationToken)
        {
            return Task.FromResult(customerExists);
        }

        public Task<CommercialAgreementSnapshot?> GetAgreementAsync(string agreementId, CancellationToken cancellationToken)
        {
            return Task.FromResult(agreement);
        }
    }
}
