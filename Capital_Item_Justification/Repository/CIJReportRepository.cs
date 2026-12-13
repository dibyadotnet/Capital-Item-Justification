using Capital_Item_Justification.Models;
using Capital_Item_Justification.Repository.Interfaces;
using Capital_Item_Justification.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Capital_Item_Justification.Repository
{
    public class CIJReportRepository : ICIJReportRepository
    {
        private readonly CIJDbContext _context;
        public CIJReportRepository(CIJDbContext context)
        {
            _context = context;
        }

        public async Task<List<CIJDetailedReportViewModel>> GetDetailedReportAsync(CIJReportFilterViewModel filter)
        {
            var result = await _context.CIJDetailedReports.FromSqlInterpolated($@"
                EXEC dbo.SP_GetCIJDetailedReport
                    @DepartmentId = {filter.DepartmentId},
                    @LocationId = {filter.LocationId},
                    @FromDate = {filter.FromDate},
                    @ToDate = {filter.ToDate},
                    @CostCenterId = {filter.CostCenterId},
                    @ItemtypeId = {filter.ItemTypeId}
                    ")
                .AsNoTracking().ToListAsync();

            return result;
        }
        public async Task<DataTable> GetDetailedReportForExcelAsync(CIJReportFilterViewModel filter)
        {
            DataTable dataTable = new();
            var connection = _context.Database.GetDbConnection();
            bool shouldCloseConnection = connection.State != ConnectionState.Open;

            try
            {
                if (shouldCloseConnection)
                {
                    await connection.OpenAsync();
                }
                await using var command = connection.CreateCommand();
                command.CommandText = "dbo.SP_GetCIJReport_Excel";
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 120;

                // Department
                var departmentParameter = command.CreateParameter();
                departmentParameter.ParameterName = "@DepartmentId";
                departmentParameter.Value =
                    (object?)filter.DepartmentId ?? DBNull.Value;
                command.Parameters.Add(departmentParameter);

                // Location
                var locationParameter = command.CreateParameter();
                locationParameter.ParameterName = "@LocationId";
                locationParameter.Value =
                    (object?)filter.LocationId ?? DBNull.Value;
                command.Parameters.Add(locationParameter);

                // From Date
                var fromDateParameter = command.CreateParameter();
                fromDateParameter.ParameterName = "@FromDate";
                fromDateParameter.Value =
                    filter.FromDate.HasValue
                        ? filter.FromDate.Value.Date
                        : DBNull.Value;
                command.Parameters.Add(fromDateParameter);

                // To Date
                var toDateParameter = command.CreateParameter();
                toDateParameter.ParameterName = "@ToDate";
                toDateParameter.Value =
                    filter.ToDate.HasValue
                        ? filter.ToDate.Value.Date
                        : DBNull.Value;
                command.Parameters.Add(toDateParameter);

                var costCenterParameter = command.CreateParameter();
                costCenterParameter.ParameterName = "@CostCenterId";
                costCenterParameter.Value =
                    (object?)filter.CostCenterId ?? DBNull.Value;
                command.Parameters.Add(costCenterParameter);

                var itemtypeParameter = command.CreateParameter();
                itemtypeParameter.ParameterName = "@ItemtypeId";
                itemtypeParameter.Value =
                    (object?)filter.ItemTypeId ?? DBNull.Value;
                command.Parameters.Add(itemtypeParameter);

                await using var reader = await command.ExecuteReaderAsync();

                dataTable.Load(reader);

                return dataTable;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                if (shouldCloseConnection && connection.State == ConnectionState.Open)
                {
                    await connection.CloseAsync();
                }
            }
        }
    }
}
