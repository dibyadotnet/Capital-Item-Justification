namespace Capital_Item_Justification.ViewModels
{
    public class CIJReportFilterViewModel
    {
        public int? DepartmentId { get; set; }
        public int? LocationId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? ItemTypeId { get; set; }
        public int? CostCenterId { get; set; }
    }
}
