using AutoMapper;
using employee_management.Data;
using employee_management.DTOs;
using employee_management.Models;
using Microsoft.EntityFrameworkCore;

namespace employee_management.Services;

public class EmployeeService : IEmployeeService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public EmployeeService ( ApplicationDbContext context , IMapper mapper )
    {
        _context=context;
        _mapper=mapper;
    }

    public async Task<IEnumerable<EmployeeDetailDto>> GetAllEmployeesAsync ( )
    {
        var employees = await _context.Employees
            .Include ( e => e.Department )
            .ToListAsync ();

        return _mapper.Map<IEnumerable<EmployeeDetailDto>> ( employees );
    }

    public async Task<EmployeeDetailDto> GetEmployeeByIdAsync ( int id )
    {
        var employee = await _context.Employees
            .Include ( e => e.Department )
            .FirstOrDefaultAsync ( e => e.EmployeeId==id );

        if (employee==null)
        {
            return null;
        }

        var employeeDto = _mapper.Map<EmployeeDetailDto> ( employee );
        employeeDto.Age=CalculateAge ( employee.DateOfBirth );
        employeeDto.YearsOfService=CalculateYearsOfService ( employee.HireDate );

        return employeeDto;
    }

    public async Task<EmployeeDetailDto> CreateEmployeeAsync ( EmployeeCreateDto employeeDto )
    {
        var employee = _mapper.Map<Employee> ( employeeDto );

        _context.Employees.Add ( employee );
        await _context.SaveChangesAsync ();

        // Add salary history
        var salaryHistory = new SalaryHistory
        {
            EmployeeId=employee.EmployeeId ,
            EffectiveDate=employee.HireDate ,
            Amount=employee.Salary ,
            Reason="Initial Hiring"
        };

        _context.SalaryHistories.Add ( salaryHistory );
        await _context.SaveChangesAsync ();

        return await GetEmployeeByIdAsync ( employee.EmployeeId );
    }

    public async Task<EmployeeDetailDto> UpdateEmployeeAsync ( EmployeeUpdateDto employeeDto )
    {
        var existingEmployee = await _context.Employees.FindAsync ( employeeDto.EmployeeId );
        if (existingEmployee==null)
        {
            return null;
        }

        _mapper.Map ( employeeDto , existingEmployee );

        _context.Employees.Update ( existingEmployee );
        await _context.SaveChangesAsync ();

        return await GetEmployeeByIdAsync ( existingEmployee.EmployeeId );
    }

    public async Task<bool> DeleteEmployeeAsync ( int id )
    {
        var employee = await _context.Employees.FindAsync ( id );
        if (employee==null)
        {
            return false;
        }

        _context.Employees.Remove ( employee );
        await _context.SaveChangesAsync ();

        return true;
    }

    public async Task<IEnumerable<EmployeeDetailDto>> SearchEmployeesAsync ( string searchTerm )
    {
        var employees = await _context.Employees
            .Include ( e => e.Department )
            .Where ( e =>
                e.FirstName.Contains ( searchTerm )||
                e.LastName.Contains ( searchTerm )||
                e.Email.Contains ( searchTerm )||
                e.JobTitle.Contains ( searchTerm ) )
            .ToListAsync ();

        return _mapper.Map<IEnumerable<EmployeeDetailDto>> ( employees );
    }

    public async Task<IEnumerable<EmployeeDetailDto>> GetEmployeesByDepartmentAsync ( int departmentId )
    {
        var employees = await _context.Employees
            .Include ( e => e.Department )
            .Where ( e => e.DepartmentId==departmentId )
            .ToListAsync ();

        return _mapper.Map<IEnumerable<EmployeeDetailDto>> ( employees );
    }

    private int CalculateAge ( DateTime? dateOfBirth )
    {
        if (!dateOfBirth.HasValue)
        {
            return 0;
        }

        var today = DateTime.Today;
        var age = today.Year-dateOfBirth.Value.Year;
        if (dateOfBirth.Value.Date>today.AddYears ( -age ))
        {
            age--;
        }
        return age;
    }

    private int CalculateYearsOfService ( DateTime hireDate )
    {
        var today = DateTime.Today;
        var years = today.Year-hireDate.Year;
        if (hireDate.Date>today.AddYears ( -years ))
        {
            years--;
        }
        return years;
    }
}