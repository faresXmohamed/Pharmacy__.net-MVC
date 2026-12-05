namespace Pharmacy.BLL.DTOs
{
    public class BranchSalesDto
    {
        public int BranchId { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public decimal TotalSales { get; set; }
    }
}