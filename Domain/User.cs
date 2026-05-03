using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain
{
    public class User
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "UserName is requied")]
        [StringLength(50, ErrorMessage = "UserName must be less than 50 characters.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Mobile number is required")]
        [Phone(ErrorMessage = "Invalid Mobile Number")]
        [StringLength(10, ErrorMessage = "Enter 10 digits mobile number")]
        public string MobileNumber { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }


        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Please Enter atleast 6 digits ")]
        public string Password { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
