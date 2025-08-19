using employee_management.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace employee_management.Controllers;

[Authorize]
[ApiController]
[Route ( "api/[controller]" )]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController ( IReportService reportService )
    {
        _reportService=reportService;
    }

    [HttpGet ( "employees/excel" )]
    public async Task<IActionResult> ExportEmployeesToExcel ( )
    {
        var fileContent = await _reportService.GenerateEmployeeExcelReportAsync ();
        return File ( fileContent , "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" , "Employees.xlsx" );
    }

    [HttpGet ( "employees/pdf" )]
    public async Task<IActionResult> ExportEmployeesToPdf ( )
    {
        var fileContent = await _reportService.GenerateEmployeePdfReportAsync ();
        return File ( fileContent , "application/pdf" , "Employees.pdf" );
    }

    [HttpGet ( "departments/excel" )]
    public async Task<IActionResult> ExportDepartmentsToExcel ( )
    {
        var fileContent = await _reportService.GenerateDepartmentExcelReportAsync ();
        return File ( fileContent , "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" , "Departments.xlsx" );
    }

    [HttpGet ( "attendance/excel" )]
    public async Task<IActionResult> ExportAttendanceToExcel ( [FromQuery] string monthYear )
    {
        var fileContent = await _reportService.GenerateAttendanceExcelReportAsync ( monthYear );
        return File ( fileContent , "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" , $"Attendance_{monthYear}.xlsx" );
    }

    [HttpGet ( "hiring-trends" )]
    public async Task<IActionResult> GetHiringTrendsReport ( )
    {
        var report = await _reportService.GenerateHiringTrendsReportAsync ();
        return Ok ( report );
    }

    [HttpGet ( "department-growth" )]
    public async Task<IActionResult> GetDepartmentGrowthReport ( )
    {
        var report = await _reportService.GenerateDepartmentGrowthReportAsync ();
        return Ok ( report );
    }

    [HttpGet ( "attendance-patterns" )]
    public async Task<IActionResult> GetAttendancePatternsReport ( [FromQuery] int? departmentId )
    {
        var report = await _reportService.GenerateAttendancePatternsReportAsync ( departmentId );
        return Ok ( report );
    }
}