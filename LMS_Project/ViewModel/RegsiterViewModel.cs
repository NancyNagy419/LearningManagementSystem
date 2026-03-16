using System.ComponentModel.DataAnnotations;

namespace LMS_Project.ViewModel
{
    public class RegsiterViewModel
    {

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]  
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Compare("Password")]
        [Display(Name = "Confirm Password")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

       
        [Required(ErrorMessage ="User Name is Required")]
        [Display(Name = "User Name")]
        public string UserName { get; set; }
        [Required]
        [Display(Name = "Full Name")]
        
        public string FullName { get; set; }

        // Student-specific fields
        [DataType(DataType.Date)]
        public DateTime? EnrollmentDate { get; set; } = DateTime.Now;

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; } = DateTime.Now;

    }
}
