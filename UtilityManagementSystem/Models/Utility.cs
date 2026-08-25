using System.ComponentModel.DataAnnotations;

namespace UtilityManagementSystem.Models
{
    public class Utility
    {
        [Key]
        public int UtilityId { get; set; }
        public string UtilityName { get; set; }
    }
}
