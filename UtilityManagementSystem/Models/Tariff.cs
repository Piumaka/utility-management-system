using System.ComponentModel.DataAnnotations;

namespace UtilityManagementSystem.Models
{
    public class Tariff
    {
        [Key]
        public int TariffId { get; set; }
        public int UtilityId { get; set; }
        public decimal RatePerUnit { get; set; }
    }
}
