using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBGRV.Application.Models.Identity
{
    public class RegistrationRequest
    {
        [Required]
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Email { get; set; }

        [Required]
        public string UserName { get; set; }

        public string? PhoneNumber { get; set; }

        //[Required]
        public bool IsActive { get; set; } 

        [Required]
        [MinLength(6)]
        public string Password { get; set; }
    }
}
