namespace UtilityManagementSystem.Models
{
    public class UnpaidBillView
    {
        public int BillId { get; set; }
        public string BillingMonth { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public string FullName { get; set; }
    }
}
