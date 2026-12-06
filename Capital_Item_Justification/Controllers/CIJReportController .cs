using Capital_Item_Justification.Controllers;
using Capital_Item_Justification.Services.Interfaces;
using Capital_Item_Justification.ViewModels;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

public class CIJReportController : Controller
{
    private readonly ICIJReportService _reportService;
    private readonly ICIJRequestService _cijService;
    private readonly ILogger<CIJReportController> _logger;
    int CompletedStatusId = 0;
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

            var data = await _reportService.GetDetailedReportAsync(filter, CompletedStatusId);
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
            var data = await _reportService.GetDetailedReportAsync(filter, CompletedStatusId);

            var departmentsList = await _cijService.GetDepartment();
            var locationList = await _cijService.GetLocation();
            ViewBag.Locations = new SelectList(locationList, "LocationId", "LocationName", filter.LocationId);
            ViewBag.Departments = new SelectList(departmentsList, "DepartmentId", "DepartmentName", filter.DepartmentId);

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

            // Fetch all filtered records (no pagination)
            var data = await _reportService.GetDetailedReportAsync(
                filter, CompletedStatusId);

            using var workbook = new XLWorkbook();

            var worksheet = workbook.Worksheets.Add("CIJ Detailed Report");

            var rows = data.Select(x => new
            {
                x.CIJNumber,
                x.RequestDate,
                x.RequesterName,
                x.DepartmentName,
                x.LocationName,
                x.ProjectId,
                x.WorkflowId,
                x.BudgetAvailable,
                x.BudgetAmount,
                x.TotalEquipmentCost,
                x.ProjectCost,
                x.SCEHCost,
                x.BeneficiaryDepartment,
                x.BeneficiaryLocation,
                x.EquipmentName,
                x.Make,
                x.Model,
                x.EquipmentCost,
                x.ApproverName,
                x.ApproverRole,
                x.ApproverDepartment,
                x.ApproverLocation,
                x.StepId,
                x.ApprovalStatusId,
                x.ApprovalAction,
                x.ApprovalActionDate,
                x.ApproverRemarks
            }).ToList();

            // Insert data into Excel
            worksheet.Cell(1, 1).InsertTable(rows);

            // Header formatting
            var header = worksheet.Row(1);

            header.Style.Font.Bold = true;
            header.Style.Font.FontColor = XLColor.White;
            header.Style.Fill.BackgroundColor =
                XLColor.FromHtml("#263B5E");

            // Worksheet formatting
            worksheet.SheetView.FreezeRows(1);
            worksheet.Columns().AdjustToContents();

            worksheet.Column(1).Width = 18;
            worksheet.Column(3).Width = 25;
            worksheet.Column(15).Width = 25;
            worksheet.Column(19).Width = 25;
            worksheet.Column(27).Width = 35;

            worksheet.Column(2).Style.DateFormat.Format =
                "dd-MMM-yyyy";

            worksheet.Column(26).Style.DateFormat.Format =
                "dd-MMM-yyyy HH:mm";

            // Generate Excel file
            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            var fileName =
                $"CIJ_Detailed_Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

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
}
