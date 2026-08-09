using ShippingPlatform.Modules.Booking.Application;
using ShippingPlatform.Modules.Commercial.Application;

namespace ShippingPlatform.Api.Infrastructure.Booking;

public sealed class AgreementEligibilityCheckerAdapter(
    IAgreementEligibilityService agreementEligibilityService) : IAgreementEligibilityChecker
{
    public async Task<ShippingPlatform.Modules.Booking.Application.AgreementEligibilityResult> CheckAsync(
        string customerId,
        string agreementId,
        string origin,
        string destination,
        string requestedVoyageId,
        CancellationToken cancellationToken)
    {
        var result = await agreementEligibilityService.CheckAsync(
            new CheckAgreementEligibilityRequest(
                customerId,
                agreementId,
                origin,
                destination,
                requestedVoyageId),
            cancellationToken);

        return new ShippingPlatform.Modules.Booking.Application.AgreementEligibilityResult(
            result.Status switch
            {
                ShippingPlatform.Modules.Commercial.Application.AgreementEligibilityStatus.Eligible
                    => ShippingPlatform.Modules.Booking.Application.AgreementEligibilityStatus.Eligible,
                ShippingPlatform.Modules.Commercial.Application.AgreementEligibilityStatus.CustomerNotFound
                    => ShippingPlatform.Modules.Booking.Application.AgreementEligibilityStatus.CustomerNotFound,
                ShippingPlatform.Modules.Commercial.Application.AgreementEligibilityStatus.AgreementNotFound
                    => ShippingPlatform.Modules.Booking.Application.AgreementEligibilityStatus.AgreementNotFound,
                ShippingPlatform.Modules.Commercial.Application.AgreementEligibilityStatus.AgreementInactive
                    => ShippingPlatform.Modules.Booking.Application.AgreementEligibilityStatus.AgreementInactive,
                _ => ShippingPlatform.Modules.Booking.Application.AgreementEligibilityStatus.AgreementIneligible
            });
    }
}
