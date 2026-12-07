using System.ComponentModel.DataAnnotations;

namespace MVC02.ViewModels.Plan
{
    public class EditPlanViewModel
    {
        public string Name { get; set; }
        [Required(ErrorMessage ="Description is required")] // client side  validation
        public string Description { get; set; }
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
        [Required(ErrorMessage = "Duration is required")]
        public int DurationDays { get; set; }

    }
}
