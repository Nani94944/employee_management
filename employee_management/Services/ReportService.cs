using employee_management.Data;
using employee_management.DTOs;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace employee_management.Services;

public class ReportService : IReportService
{
    private readonly ApplicationDbContext _context;

    public ReportService ( ApplicationDbContext context )
    {
        _context=context;
    }

    public async Task<byte[]> GenerateEmployeeExcelReportAsync ( )
    {
        var employees = await _context.Employees
            .Include ( e => e.Department )
            .ToListAsync ();

        using var package = new ExcelPackage ();
        var worksheet = package.Workbook.Worksheets.Add ( "Employees" );

        // Add headers
        worksheet.Cells[1 , 1].Value="Employee ID";
        worksheet.Cells[1 , 2].Value="Full Name";
        worksheet.Cells[1 , 3].Value="Email";
        worksheet.Cells[1 , 4].Value="Phone";
        worksheet.Cells[1 , 5].Value="Department";
        worksheet.Cells[1 , 6].Value="Job Title";
        worksheet.Cells[1 , 7].Value="Hire Date";
        worksheet.Cells[1 , 8].Value="Salary";

        // Add data
        for (int i = 0; i<employees.Count; i++)
        {
            var employee = employees[i];
            worksheet.Cells[i+2 , 1].Value=employee.EmployeeId;
            worksheet.Cells[i+2 , 2].Value=$"{employee.FirstName} {employee.LastName}";
            worksheet.Cells[i+2 , 3].Value=employee.Email;
            worksheet.Cells[i+2 , 4].Value=employee.PhoneNumber;
            worksheet.Cells[i+2 , 5].Value=employee.Department?.DepartmentName;
            worksheet.Cells[i+2 , 6].Value=employee.JobTitle;
            worksheet.Cells[i+2 , 7].Value=employee.HireDate.ToString ( "yyyy-MM-dd" );
            worksheet.Cells[i+2 , 8].Value=employee.Salary;
        }

        // Auto fit columns
        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns ();

        return package.GetAsByteArray ();
    }

    public async Task<byte[]> GenerateEmployeePdfReportAsync ( )
    {
        var employees = await _context.Employees
            .Include ( e => e.Department )
            .ToListAsync ();

        using var memoryStream = new MemoryStream ();
        var document = new Document ( PageSize.A4 , 25 , 25 , 30 , 30 );
        var writer = PdfWriter.GetInstance ( document , memoryStream );

        document.Open ();

        // Add title
        var titleFont = FontFactory.GetFont ( FontFactory.HELVETICA_BOLD , 18 , BaseColor.BLACK );
        var title = new Paragraph ( "Employee Report" , titleFont )
        {
            Alignment=Element.ALIGN_CENTER ,
            SpacingAfter=20
        };
        document.Add ( title );

        // Add table
        var table = new PdfPTable ( 7 )
        {
            WidthPercentage=100 ,
            SpacingBefore=10f ,
            SpacingAfter=10f
        };

        // Add headers
        table.AddCell ( "ID" );
        table.AddCell ( "Name" );
        table.AddCell ( "Email" );
        table.AddCell ( "Department" );
        table.AddCell ( "Job Title" );
        table.AddCell ( "Hire Date" );
        table.AddCell ( "Salary" );

        // Add data
        foreach (var employee in employees)
        {
            table.AddCell ( employee.EmployeeId.ToString () );
            table.AddCell ( $"{employee.FirstName} {employee.LastName}" );
            table.AddCell ( employee.Email );
            table.AddCell ( employee.Department?.DepartmentName??"N/A" );
            table.AddCell ( employee.JobTitle );
            table.AddCell ( employee.HireDate.ToString ( "yyyy-MM-dd" ) );
            table.AddCell ( employee.Salary.ToString ( "C" ) );
        }

        document.Add ( table );
        document.Close ();

        return memoryStream.ToArray ();
    }

    public async Task<HiringTrendsReportDto> GenerateHiringTrendsReportAsync ( )
    {
        var hiringData = await _context.Employees
            .GroupBy ( e => new { e.HireDate.Year , e.HireDate.Month } )
            .Select ( g => new
            {
                Year = g.Key.Year ,
                Month = g.Key.Month ,
                Count = g.Count ()
            } )
            .OrderBy ( x => x.Year )
            .ThenBy ( x => x.Month )
            .ToListAsync ();

        var report = new HiringTrendsReportDto
        {
            Labels=hiringData.Select ( x => $"{x.Year}-{x.Month:00}" ).ToList () ,
            Data=hiringData.Select ( x => x.Count ).ToList ()
        };

        return report;
    }

    public async Task<DepartmentGrowthReportDto> GenerateDepartmentGrowthReportAsync ( )
    {
        var growthData = await _context.Departments
            .Include ( d => d.Employees )
            .Select ( d => new DepartmentGrowthDto
            {
                DepartmentName=d.DepartmentName ,
                EmployeeCount=d.Employees.Count ,
                EstablishedYear=d.EstablishedDate.Year
            } )
            .ToListAsync ();

        var report = new DepartmentGrowthReportDto
        {
            Departments=growthData
        };

        return report;
    }

    public async Task<AttendancePatternsReportDto> GenerateAttendancePatternsReportAsync ( int? departmentId )
    {
        var query = _context.Attendance.AsQueryable ();

        if (departmentId.HasValue)
        {
            query=query.Where ( a => a.Employee.DepartmentId==departmentId );
        }

        var attendanceData = await query
            .GroupBy ( a => a.Status )
            .Select ( g => new AttendancePatternDto
            {
                Status=g.Key ,
                Count=g.Count ()
            } )
            .ToListAsync ();

        var report = new AttendancePatternsReportDto
        {
            Statuses=attendanceData.Select ( x => x.Status ).ToList () ,
            Counts=attendanceData.Select ( x => x.Count ).ToList ()
        };

        return report;
    }
}