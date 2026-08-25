using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UtilityManagementSystem.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        public int BillId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal AmountPaid { get; set; }
        public string PaymentMethod { get; set; }

        [ForeignKey("BillId")]
        public Bill Bill { get; set; }
    }
}
