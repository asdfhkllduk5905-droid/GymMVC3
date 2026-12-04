using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels
{
    public class EditPlanViewModel
    {
        //  public int Id { get; set; }
        [Display(Name ="Name")]
        public string PlanName { get; set; }

        [Required(ErrorMessage ="Description is required !")]
        [StringLength (200, MinimumLength =5,ErrorMessage = "Description must be between 5 and 200")]
        public string Description {  get; set; }

        [Required (ErrorMessage = "DurationDays is required !")]
        [Range(1,365, ErrorMessage = "DurationDays must be Between 1 And 365")]
        [Display(Name = "Duration(Days)")]
        public int DurationDays {  get; set; }
        [Required (ErrorMessage ="Price is requred !")]
        [Range(0.01,10000, ErrorMessage ="price must be greater than 0")]
        [Display(Name ="Price(EGP)")]
        public decimal Price {  get; set; }







    }
}
