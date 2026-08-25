using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UtilityManagementSystem.Models
{
    public class Bill
    {
        [Key]
        public int BillId { get; set; }

        public int MeterId { get; set; }
        public string BillingMonth { get; set; }
        public decimal TotalUnits { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }

        [ForeignKey("MeterId")]
        public Meter Meter { get; set; }
    }
}
