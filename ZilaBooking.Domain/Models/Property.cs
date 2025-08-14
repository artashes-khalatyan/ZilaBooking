namespace ZilaBooking.Domain.Models
{
    public class Property : BaseEntity
    {
        public int OwnerId { get; set; }
        public User Owner { get; set; } = default!;

        public string Title { get; set; } = default!;
        public string? Description { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = default!;

        public decimal DailyRate { get; set; }

        public int MaxGuests { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<PropertyFeature> PropertyFeatures { get; set; } = new List<PropertyFeature>();

    }
}
