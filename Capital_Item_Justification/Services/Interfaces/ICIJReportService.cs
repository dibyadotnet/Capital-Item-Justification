using Capital_Item_Justification.ViewModels;
using System.Data;

namespace Capital_Item_Justification.Services.Interfaces
{
    public interface ICIJReportService
    {
        Task<List<CIJDetailedReportViewModel>> GetDetailedReportAsync(CIJReportFilterViewModel filter);
        Task<DataTable> GetDetailedReportForExcelAsync(CIJReportFilterViewModel filter);
    }
}
