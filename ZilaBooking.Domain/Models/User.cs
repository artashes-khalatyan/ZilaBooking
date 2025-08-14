using ZilaBooking.Domain.Enums;

namespace ZilaBooking.Domain.Models
{
    public class User : BaseEntity
    {
        public string Username { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        public UserRole Role { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
