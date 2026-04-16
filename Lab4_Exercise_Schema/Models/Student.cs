using System.ComponentModel.DataAnnotations;

namespace Lab4_Exercise_Schema.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Student Number")]
        public string Nim { get; set; } = string.Empty;
        [Required]
        public string Name { get; set; } = string.Empty;
        [Display(Name = "Program Study")]
        public string ProgramStudy { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}