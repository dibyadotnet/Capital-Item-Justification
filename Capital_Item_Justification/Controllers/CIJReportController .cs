using Capital_Item_Justification.Controllers;
using Capital_Item_Justification.Services.Interfaces;
using Capital_Item_Justification.ViewModels;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;

public class CIJReportController : Controller
{
    private readonly ICIJReportService _reportService;
    private readonly ICIJRequestService _cijService;
    private readonly ILogger<CIJReportController> _logger;
    private string? workingRoleId => HttpContext.Session.GetString("WorkingRoleId");
    private string? workingRoleName => HttpContext.Session.GetString("WorkingRoleName");
    private string? assignmentId => HttpContext.Session.GetString("WorkingAssignmentId");
    private int? workingDepartmentId => HttpContext.Session.GetInt32("WorkingDepartmentId");
    private int? workingLocationId => HttpContext.Session.GetInt32("WorkingLocationId");
    public CIJReportController(ICIJReportService reportService, ICIJRequestService cijService, ILogger<CIJReportController> logger)
    {
        _reportService = reportService;
        _cijService = cijService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> CIJReport(int page = 1, int pageSize = 10)
    {
        List<CIJDetailedReportViewModel> vm = new();
        CIJReportListViewModel model = new CIJReportListViewModel();
        CIJReportFilterViewModel filter = new();
        try
        {
            var departmentsList = await _cijService.GetDepartment();
            var locationList = await _cijService.GetLocation();
            ViewBag.Locations = new SelectList(locationList, "LocationId", "LocationName");
            ViewBag.Departments = new SelectList(departmentsList, "DepartmentId", "DepartmentName");
            ViewBag.ItemTypes = new SelectList(await _cijService.GetItemType(),"ItemTypeId","ItemTypeCode");
            ViewBag.CostCenters = new SelectList(await _cijService.GetCostCenter(),"CostCenterId","CostCenterName");
            var data = await _reportService.GetDetailedReportAsync(filter);
            if (workingRoleName == "HOD")
            {
                data = data.Where(a => a.RequestDepartmentId == workingDepartmentId && a.LocationId == workingLocationId).ToList();
            }
            var totalRecords = data.Count();
            List<CIJDetailedReportViewModel> reportsData = data.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            model = new CIJReportListViewModel
            {
                ReportList = reportsData,
                Pagination = new PaginationViewModel
                {
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = totalPages,
                    ControllerName = "CIJReport",
                    ActionName = "CIJReport"
                }
            };

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while loading the CIJ Detailed Report.");
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] CIJReportFilterViewModel filter, int page = 1, int pageSize = 10)
    {
        List<CIJDetailedReportViewModel> vm = new();
        CIJReportListViewModel model = new CIJReportListViewModel();
        try
        {
            if (filter.FromDate.HasValue && filter.ToDate.HasValue && filter.FromDate.Value.Date > filter.ToDate.Value.Date)
            {
                return BadRequest("From Date cannot be greater than To Date.");
            }
            var data = await _reportService.GetDetailedReportAsync(filter);

            var departmentsList = await _cijService.GetDepartment();
            var locationList = await _cijService.GetLocation();
            ViewBag.Locations = new SelectList(locationList, "LocationId", "LocationName", filter.LocationId);
            ViewBag.Departments = new SelectList(departmentsList, "DepartmentId", "DepartmentName", filter.DepartmentId);
            ViewBag.ItemTypes = new SelectList(await _cijService.GetItemType(), "ItemTypeId", "ItemTypeCode", filter.ItemTypeId);
            ViewBag.CostCenters = new SelectList(await _cijService.GetCostCenter(), "CostCenterId", "CostCenterName",filter.CostCenterId);
            ViewBag.FromDate = filter.FromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = filter.ToDate?.ToString("yyyy-MM-dd");
            if (workingRoleName == "HOD")
            {
                data = data.Where(a => a.RequestDepartmentId == workingDepartmentId && a.LocationId == workingLocationId).ToList();
            }
            var totalRecords = data.Count();
            List<CIJDetailedReportViewModel> reportsData = data.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            model = new CIJReportListViewModel
            {
                ReportList = reportsData,
                Pagination = new PaginationViewModel
                {
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords,
                    TotalPages = totalPages,
                    ControllerName = "CIJReport",
                    ActionName = "Search"
                }
            };

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while searching the CIJ Detailed Report.");
        }

        return View("CIJReport", model);
    }

    [HttpGet]
    public async Task<IActionResult> ExportExcel([FromQuery] CIJReportFilterViewModel filter)
    {
        try
        {
            // Validate date range
            if (filter.FromDate.HasValue &&
                filter.ToDate.HasValue &&
                filter.FromDate.Value.Date > filter.ToDate.Value.Date)
            {
                return BadRequest("Invalid date range.");
            }

            // Fetch all filtered records using ADO.NET
            // Dynamic approver columns are returned by the stored procedure
            DataTable data = await _reportService.GetDetailedReportForExcelAsync(filter);
            var filteredData = data.AsEnumerable();
            if (workingRoleName == "HOD")
            {
                var departmentsList = await _cijService.GetDepartment();
                string? workingDepartmentName = departmentsList.Where(a => a.DepartmentId == workingDepartmentId).Select(a => a.DepartmentName).FirstOrDefault();
                var locationsList = await _cijService.GetLocation();
                string? workingLocationName = locationsList.Where(a => a.LocationId == workingLocationId).Select(a => a.LocationName).FirstOrDefault();
                filteredData = data.AsEnumerable().Where(row => row.Field<string>("DepartmentName") == workingDepartmentName && row.Field<string>("LocationName") == workingLocationName);
            }

            //    var filteredData = dataTable.AsEnumerable().Where(row => !dataTable.Columns.Cast<DataColumn>()
            //.Any(col => col.ColumnName.StartsWith("ApprovedStatus") && row[col].ToString() == "Completed"));
             data = filteredData.Any() ? filteredData.CopyToDataTable() : data.Clone();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("CIJ Detailed Report");

            // Insert all data including dynamic approver columns
            worksheet.Cell(1, 1).InsertTable(data, "CIJReport", true);

            // Header formatting
            var header = worksheet.Row(1);
            header.Style.Font.Bold = true;
            header.Style.Font.FontColor = XLColor.White;
            header.Style.Fill.BackgroundColor = XLColor.FromHtml("#263B5E");
            header.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            header.Height = 25;
            // Worksheet formatting
            worksheet.SheetView.FreezeRows(1);
            worksheet.Columns().AdjustToContents();

            // Main column widths
            SetColumnWidth(data, worksheet, "CIJNumber", 18);
            SetColumnWidth(data, worksheet, "RequesterName", 25);
            SetColumnWidth(data, worksheet, "DepartmentName", 22);
            SetColumnWidth(data, worksheet, "LocationName", 22);
            SetColumnWidth(data, worksheet, "EquipmentName", 25);
            SetColumnWidth(data, worksheet, "Make", 18);
            SetColumnWidth(data, worksheet, "Model", 18);
            SetColumnWidth(data, worksheet, "BeneficiaryDepartment", 30);
            SetColumnWidth(data, worksheet, "BeneficiaryLocation", 30);
            SetColumnWidth(data, worksheet, "Justification", 40);

            // Request date formatting
            FormatDateColumn(data, worksheet, "RequestDate", "dd-MMM-yyyy");

            // Dynamic approver column formatting
            foreach (DataColumn column in data.Columns)
            {
                string columnName = column.ColumnName;
                int columnIndex = column.Ordinal + 1;

                if (columnName.StartsWith(
                    "ApproverDate",
                    StringComparison.OrdinalIgnoreCase))
                {
                    worksheet.Column(columnIndex)
                        .Style.DateFormat.Format = "dd-MMM-yyyy HH:mm";
                }
                else if (columnName.StartsWith(
                    "ApproverName",
                    StringComparison.OrdinalIgnoreCase))
                {
                    worksheet.Column(columnIndex).Width = 22;
                }
                else if (columnName.StartsWith(
                    "ApproverRole",
                    StringComparison.OrdinalIgnoreCase))
                {
                    worksheet.Column(columnIndex).Width = 20;
                }
                else if (columnName.StartsWith("ApprovedStatus",
                StringComparison.OrdinalIgnoreCase))
                {
                    worksheet.Column(columnIndex).Width = 20;
                }
                else if (columnName.StartsWith("ApproverRemarks",
                    StringComparison.OrdinalIgnoreCase))
                {
                    worksheet.Column(columnIndex).Width = 35;
                    worksheet.Column(columnIndex)
                        .Style.Alignment.WrapText = true;
                }
            }

            // Generate Excel file
            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            var fileName =
                $"CIJ_Detailed_Report_{DateTime.Now:ddMMyyyy}.xlsx";

            _logger.LogInformation(
                "CIJ Detailed Report exported successfully. Record count: {RecordCount}",
                data.Rows.Count);

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error occurred while exporting CIJ Detailed Report.");

            TempData["ErrorMessage"] =
                "Unable to export the CIJ report. Please try again later.";

            return RedirectToAction(nameof(CIJReport));
        }
    }

    // Helper method to set column width
    private static void SetColumnWidth(
        DataTable data,
        IXLWorksheet worksheet,
        string columnName,
        double width)
    {
        if (data.Columns.Contains(columnName))
        {
            worksheet.Column(data.Columns[columnName]!.Ordinal + 1)
                .Width = width;
        }
    }

    // Helper method to format date columns
    private static void FormatDateColumn(
        DataTable data,
        IXLWorksheet worksheet,
        string columnName,
        string format)
    {
        if (data.Columns.Contains(columnName))
        {
            worksheet.Column(data.Columns[columnName]!.Ordinal + 1)
                .Style.DateFormat.Format = format;
        }
    }
}
