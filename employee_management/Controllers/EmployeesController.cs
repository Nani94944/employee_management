using employee_management.DTOs;
using employee_management.Models;
using employee_management.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace employee_management.Controllers;

[Authorize]
[ApiController]
[Route ( "api/[controller]" )]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController ( IEmployeeService employeeService )
    {
        _employeeService=employeeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllEmployees ( )
    {
        var employees = await _employeeService.GetAllEmployeesAsync ();
        return Ok ( employees );
    }

    [HttpGet ( "{id}" )]
    public async Task<IActionResult> GetEmployeeById ( int id )
    {
        var employee = await _employeeService.GetEmployeeByIdAsync ( id );
        if (employee==null)
        {
            return NotFound ();
        }
        return Ok ( employee );
    }

    [HttpPost]
    [Authorize ( Roles = "Admin,HR" )]
    public async Task<IActionResult> CreateEmployee ( [FromBody] EmployeeCreateDto employeeDto )
    {
        if (!ModelState.IsValid)
        {
            return BadRequest ( ModelState );
        }

        var createdEmployee = await _employeeService.CreateEmployeeAsync ( employeeDto );
        return CreatedAtAction ( nameof ( GetEmployeeById ) , new { id = createdEmployee.EmployeeId } , createdEmployee );
    }

    [HttpPut ( "{id}" )]
    [Authorize ( Roles = "Admin,HR" )]
    public async Task<IActionResult> UpdateEmployee ( int id , [FromBody] EmployeeUpdateDto employeeDto )
    {
        if (id!=employeeDto.EmployeeId)
        {
            return BadRequest ();
        }

        if (!ModelState.IsValid)
        {
            return BadRequest ( ModelState );
        }

        var updatedEmployee = await _employeeService.UpdateEmployeeAsync ( employeeDto );
        if (updatedEmployee==null)
        {
            return NotFound ();
        }

        return Ok ( updatedEmployee );
    }

    [HttpDelete ( "{id}" )]
    [Authorize ( Roles = "Admin" )]
    public async Task<IActionResult> DeleteEmployee ( int id )
    {
        var result = await _employeeService.DeleteEmployeeAsync ( id );
        if (!result)
        {
            return NotFound ();
        }

        return NoContent ();
    }

    [HttpGet ( "search" )]
    public async Task<IActionResult> SearchEmployees ( [FromQuery] string searchTerm )
    {
        var employees = await _employeeService.SearchEmployeesAsync ( searchTerm );
        return Ok ( employees );
    }

    [HttpGet ( "department/{departmentId}" )]
    public async Task<IActionResult> GetEmployeesByDepartment ( int departmentId )
    {
        var employees = await _employeeService.GetEmployeesByDepartmentAsync ( departmentId );
        return Ok ( employees );
    }
}