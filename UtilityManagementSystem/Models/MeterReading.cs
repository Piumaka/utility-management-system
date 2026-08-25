using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UtilityManagementSystem.Models
{
    public class MeterReading
    {
        [Key]
        public int ReadingId { get; set; }

        public int MeterId { get; set; }
        public DateTime ReadingDate { get; set; }
        public decimal UnitsConsumed { get; set; }

        [ForeignKey("MeterId")]
        public Meter Meter { get; set; }
    }
}
