namespace Capital_Item_Justification.ViewModels
{
    public class CIJReportListViewModel
    {
        public List<CIJDetailedReportViewModel> ReportList { get; set; }= new();
        public PaginationViewModel Pagination { get; set; }= new();
    }
}
