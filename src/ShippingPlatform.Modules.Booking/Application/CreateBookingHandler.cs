using Microsoft.Extensions.Logging;
using BookingAggregate = ShippingPlatform.Modules.Booking.Domain.Booking;
using ShippingPlatform.Modules.Booking.Domain;

namespace ShippingPlatform.Modules.Booking.Application;

public sealed class CreateBookingHandler(
    IAgreementEligibilityChecker agreementEligibilityChecker,
    IBookingRepository bookingRepository,
    ILogger<CreateBookingHandler> logger)
{
    public async Task<CreateBookingResult> HandleAsync(
        CreateBookingCommand command,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Creating booking for Customer {CustomerId} using Agreement {AgreementId}",
            command.CustomerId,
            command.AgreementId);

        var eligibilityResult = await agreementEligibilityChecker.CheckAsync(
            command.CustomerId,
            command.AgreementId,
            command.Origin,
            command.Destination,
            command.RequestedVoyageId,
            cancellationToken);

        if (!eligibilityResult.IsEligible)
        {
            throw eligibilityResult.Status switch
            {
                AgreementEligibilityStatus.CustomerNotFound => new CommercialEligibilityException(
                    eligibilityResult.Status,
                    $"Customer '{command.CustomerId}' was not found."),
                AgreementEligibilityStatus.AgreementNotFound => new CommercialEligibilityException(
                    eligibilityResult.Status,
                    $"Agreement '{command.AgreementId}' was not found."),
                AgreementEligibilityStatus.AgreementInactive => new CommercialEligibilityException(
                    eligibilityResult.Status,
                    $"Agreement '{command.AgreementId}' is inactive."),
                _ => new CommercialEligibilityException(
                    eligibilityResult.Status,
                    $"Agreement '{command.AgreementId}' is not eligible for booking creation.")
            };
        }

        var booking = BookingAggregate.Create(
            CustomerId.Create(command.CustomerId),
            AgreementId.Create(command.AgreementId),
            Origin.Create(command.Origin),
            Destination.Create(command.Destination),
            RequestedVoyageId.Create(command.RequestedVoyageId));

        await bookingRepository.AddAsync(booking, cancellationToken);
        await bookingRepository.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Booking {BookingId} created", booking.Id.Value);

        return new CreateBookingResult(booking.Id.Value, booking.Status.ToString());
    }
}
