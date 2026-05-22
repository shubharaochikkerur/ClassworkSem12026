using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ApplyingTriggers.ViewModels
{
    public class StudentEditView
    {
        public int StudentId { get; set; }
        [Required, StringLength(50)]
        [Display(Name ="First name")]
        public string FirstName {  get; set; } = string.Empty;
        [Required, StringLength(50)]
        [Display(Name ="Last name")]
        public string LastName {  get; set; } = string.Empty;
        [Required]
        public string CourseCode { get; set; } = null!;

        public IEnumerable<SelectListItem> Courses { get; set; } = Enumerable.Empty<SelectListItem>();

        //display only property that shows course fee amount. we will a method (action) in the controller to set this value
        public decimal CourseFee { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Phone]
        public string Phone { get; set; } = string.Empty;
    }
}
