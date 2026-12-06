using Capital_Item_Justification.Models;
using Capital_Item_Justification.Repository.Interfaces;
using Capital_Item_Justification.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Capital_Item_Justification.Repository
{
    public class CIJReportRepository : ICIJReportRepository
    {
        private readonly CIJDbContext _context;
        public CIJReportRepository(CIJDbContext context)
        {
            _context = context;
        }

        public async Task<List<CIJDetailedReportViewModel>> GetDetailedReportAsync(CIJReportFilterViewModel filter, int completedStatusId)
        {
            var result = await _context.CIJDetailedReports.FromSqlInterpolated($@"
                EXEC dbo.SP_GetCIJDetailedReport
                    @DepartmentId = {filter.DepartmentId},
                    @LocationId = {filter.LocationId},
                    @FromDate = {filter.FromDate},
                    @ToDate = {filter.ToDate},
                    @CompletedStatusId = {completedStatusId}")
                .AsNoTracking().ToListAsync();

            return result;
        }
    }
}
