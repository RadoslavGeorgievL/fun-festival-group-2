using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Classes;

namespace DTOModels
{
    public class TicketDTO
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        [Required]
        public Festival festival { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string ticketType { get; set; }

        [Required]
        public double ticketPrice { get; set; }

        [Required]
        public double totalPrice { get; set; }
    }
}
