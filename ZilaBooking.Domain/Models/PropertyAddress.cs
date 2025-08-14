namespace ZilaBooking.Domain.Models
{
    public class PropertyAddress
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }
        public Property Property { get; set; } = default!;

        public int AddressId { get; set; }
        public Address Address { get; set; } = default!;
    }
}
