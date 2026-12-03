using adEvents.Domain;
using adEvents.Domain.Entities;
using adEvents.Domain.Enums;
using Xunit;

namespace adEvents.Tests.Domain;

public class BookingTests
{
    [Fact]
    public void Cancel_marks_the_booking_cancelled_and_records_the_time()
    {
        var booking = new Booking();
        booking.Cancel();

        Assert.Equal(BookingStatus.Cancelled, booking.Status);
        Assert.NotNull(booking.CancelledAtUtc);
    }

    [Fact]
    public void Cancelling_twice_is_rejected()
    {
        var booking = new Booking();
        booking.Cancel();
        Assert.Throws<DomainException>(() => booking.Cancel());
    }
}
