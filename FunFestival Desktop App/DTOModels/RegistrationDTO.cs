using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOModels
{
    public class RegistrationDTO
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        [Required]
        public string Password { get; set; }
        [Required, Range(typeof(DateTime), "01/01/1924", "01/01/2006", ErrorMessage = "Date of Birth must be between 1924 and 2006.")]
        public DateTime DateOfBirth { get; set; }
        [Required]
        public string Gender { get; set; }

        // Address fields
        [Required]
        public string StreetName { get; set; }
        [Required, Range(1, int.MaxValue, ErrorMessage = "Please enter a valid number!")]
        public int StreetNumber { get; set; }
        [Required]
        public string PostCode { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public string Country { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
    }
}
