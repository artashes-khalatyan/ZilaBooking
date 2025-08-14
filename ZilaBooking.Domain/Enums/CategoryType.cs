using System.ComponentModel.DataAnnotations;

namespace ZilaBooking.Domain.Enums
{
    public enum CategoryType
    {
        [Display(Name = "House")]
        House = 0,
        [Display(Name = "Villa")]
        Villa = 1
    }
}
