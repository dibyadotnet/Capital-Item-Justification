namespace Capital_Item_Justification.ViewModels
{
    public class CIJReportListViewModel
    {
        public List<CIJDetailedReportViewModel> ReportList { get; set; }= new();
        public PaginationViewModel Pagination { get; set; }= new();
        public int? DepartmentId { get; set; }
        public int? LocationId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? ItemTypeId { get; set; }
        public int? CostCenterId { get; set; }
    }
}
