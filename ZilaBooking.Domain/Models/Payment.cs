using ZilaBooking.Domain.Enums;

namespace ZilaBooking.Domain.Models
{
    public class Payment : BaseEntity
    {
        public int BookingId { get; set; }
        public Booking Booking { get; set; } = default!;

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        public PaymentMethod Method { get; set; } = PaymentMethod.Unknown;

        public PaymentStatus Status { get; set; } = PaymentStatus.NotPaid;
    }
}
