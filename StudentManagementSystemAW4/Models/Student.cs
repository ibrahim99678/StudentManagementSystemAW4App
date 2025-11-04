using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystemAW4.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(50, ErrorMessage = "Name should not exceed 50 characters!")]
        public string Name { get; set; }=string.Empty;
        [Required, EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }=string.Empty;
        [Required, StringLength(50, ErrorMessage = "Department should not exceed 50 characters!")]
        public string Department { get; set; }=string.Empty;
    }
}
