namespace Capital_Item_Justification.ViewModels
{
    public class CIJDetailedReportViewModel
    {
        public int CIJId { get; set; }
        public string? CIJNumber { get; set; }
        public DateTime RequestDate { get; set; }
        public string? RequesterName {  get; set; }
        public int RequestDepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public int LocationId { get; set; }
        public string? LocationName { get; set; }
        public string? CostCenterName { get; set; }
        public string? ItemTypeName {  get; set; }
        public string? BudgetAvailable { get; set; }
        public decimal? BudgetAmount { get; set; }
        public decimal? TotalEquipmentCost { get; set; }
        public decimal? ProjectCost { get; set; }
        public decimal? SCEHCost { get; set; }
        public string? BeneficiaryDepartment { get; set; }
        public string? BeneficiaryLocation { get; set; }
    }
}
