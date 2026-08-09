using Microsoft.AspNetCore.Mvc;
using ShippingPlatform.Api.Contracts;
using ShippingPlatform.Modules.Booking.Application;

namespace ShippingPlatform.Api.Controllers;

[ApiController]
[Route("api/bookings")]
public sealed class BookingsController(CreateBookingHandler createBookingHandler) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(CreateBookingResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create(
        [FromBody] CreateBookingRequest request,
        CancellationToken cancellationToken)
    {
        var result = await createBookingHandler.HandleAsync(
            new CreateBookingCommand(
                request.CustomerId!,
                request.AgreementId!,
                request.Origin!,
                request.Destination!,
                request.RequestedVoyageId!),
            cancellationToken);

        var response = new CreateBookingResponse(result.BookingId, result.Status);
        return Created($"/api/bookings/{result.BookingId}", response);
    }
}
