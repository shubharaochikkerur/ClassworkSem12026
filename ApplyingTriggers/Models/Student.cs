using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApplyingTriggers.Models
{
    public class Student
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int StudentId { get; set; }
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = null!;
        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = null!;

        [ForeignKey(nameof(CourseCode))]
        [StringLength(8, MinimumLength = 8,
            ErrorMessage = "Course code must be 8 characters long")]
        public string CourseCode { get; set; } = null!;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Phone]
        public string Phone { get; set; } = string.Empty;
        [Column(TypeName = "decimal(8,2)")]
        public decimal FeePending { get; set; }

        [ValidateNever]
        public CourseDetails? CourseDetails { get; set; } = null!; //navigation property

        [ValidateNever]
        public ICollection<FeeTransaction>? FeeTransaction { get; set; } = null!; //navigation property
    }
}
