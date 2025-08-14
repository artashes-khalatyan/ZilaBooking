using ZilaBooking.Domain.Enums;

namespace ZilaBooking.Domain.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;

        public CategoryType CategoryType { get; set; }
    }
}
