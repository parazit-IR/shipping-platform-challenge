using BookingAggregate = ShippingPlatform.Modules.Booking.Domain.Booking;

namespace ShippingPlatform.Modules.Booking.Application;

public interface IBookingRepository
{
    Task AddAsync(BookingAggregate booking, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
