using Microsoft.EntityFrameworkCore;
using ShippingPlatform.Api.Infrastructure.Persistence.Booking;
using ShippingPlatform.Api.Infrastructure.Persistence.Commercial;

namespace ShippingPlatform.Api.Infrastructure.Persistence;

public sealed class DatabaseInitializationHostedService(
    IServiceProvider serviceProvider,
    ILogger<DatabaseInitializationHostedService> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var bookingDbContext = scope.ServiceProvider.GetRequiredService<BookingDbContext>();
        var commercialDbContext = scope.ServiceProvider.GetRequiredService<CommercialDbContext>();

        logger.LogInformation("Ensuring PostgreSQL database exists for Booking and Commercial modules");
        await bookingDbContext.Database.OpenConnectionAsync(cancellationToken);

        try
        {
            await bookingDbContext.Database.ExecuteSqlRawAsync(
                """
                CREATE SCHEMA IF NOT EXISTS booking;
                CREATE TABLE IF NOT EXISTS booking.bookings
                (
                    booking_id varchar(64) PRIMARY KEY,
                    customer_id varchar(64) NOT NULL,
                    agreement_id varchar(64) NOT NULL,
                    origin varchar(256) NOT NULL,
                    destination varchar(256) NOT NULL,
                    requested_voyage_id varchar(64) NOT NULL,
                    status varchar(64) NOT NULL,
                    created_at timestamptz NOT NULL
                );
                """,
                cancellationToken);

            await commercialDbContext.Database.ExecuteSqlRawAsync(
                """
                CREATE SCHEMA IF NOT EXISTS commercial;
                CREATE TABLE IF NOT EXISTS commercial.customers
                (
                    customer_id varchar(64) PRIMARY KEY,
                    display_name varchar(256) NOT NULL
                );

                CREATE TABLE IF NOT EXISTS commercial.agreements
                (
                    agreement_id varchar(64) PRIMARY KEY,
                    customer_id varchar(64) NOT NULL,
                    is_active boolean NOT NULL
                );
                """,
                cancellationToken);
        }
        finally
        {
            await bookingDbContext.Database.CloseConnectionAsync();
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
