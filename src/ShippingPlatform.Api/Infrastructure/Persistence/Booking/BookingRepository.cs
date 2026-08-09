using BookingAggregate = ShippingPlatform.Modules.Booking.Domain.Booking;
using ShippingPlatform.Api.Infrastructure.Persistence.Booking.Entities;
using ShippingPlatform.Modules.Booking.Application;

namespace ShippingPlatform.Api.Infrastructure.Persistence.Booking;

public sealed class BookingRepository(BookingDbContext dbContext) : IBookingRepository
{
    public Task AddAsync(BookingAggregate booking, CancellationToken cancellationToken)
    {
        var record = new BookingRecord
        {
            BookingId = booking.Id.Value,
            CustomerId = booking.CustomerId.Value,
            AgreementId = booking.AgreementId.Value,
            Origin = booking.Origin.Value,
            Destination = booking.Destination.Value,
            RequestedVoyageId = booking.RequestedVoyageId.Value,
            Status = booking.Status.ToString(),
            CreatedAt = booking.CreatedAt
        };

        return dbContext.Bookings.AddAsync(record, cancellationToken).AsTask();
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
