using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UtilityManagementSystem.Models
{
    public class Meter
    {
        [Key]
        public int MeterId { get; set; }

        public int CustomerId { get; set; }
        public int UtilityId { get; set; }

        public string MeterNumber { get; set; }
        public DateTime InstallDate { get; set; }

        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        [ForeignKey("UtilityId")]
        public Utility Utility { get; set; }
    }
}
