using ZilaBooking.Domain.Enums;

namespace ZilaBooking.Domain.Models
{
    public class Booking : BaseEntity
    {
        public int PropertyId { get; set; }
        public Property Property { get; set; } = default!;

        public int UserId { get; set; }
        public User User { get; set; } = default!;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public decimal TotalPrice { get; set; }

        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public string? Comment { get; set; }

    }
}
