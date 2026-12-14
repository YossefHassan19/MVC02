using System.ComponentModel.DataAnnotations;

namespace MVC02.ViewModels.Membership
{
    public class CreateMembershipViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please choose a plan")]
        [Display(Name = "Plan")]
        public int PlanId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please choose a member")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }
    }
}
