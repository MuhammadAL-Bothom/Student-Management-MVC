using System.ComponentModel.DataAnnotations;

namespace StudentMVC.Models
{
    public class Student
    {
        [Key]              // ✅ اجبار EF يعتبرها Primary Key
        public int Id { get; set; }

        [Required]
        [Display(Name = "Student Name")]
        public string FullName { get; set; } = "";

        [Required]
        [Display(Name = "Student ID")]
        public string StudentNumber { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        public string Program { get; set; } = "";
    }
}
