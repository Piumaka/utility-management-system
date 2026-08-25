using System.ComponentModel.DataAnnotations;

namespace UtilityManagementSystem.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [Required]
        public string FullName { get; set; }

        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string CustomerType { get; set; }
    }
}
