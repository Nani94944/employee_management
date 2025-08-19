using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace employee_management.Models;

public class Employee
{
    [Key]
    public int EmployeeId { get; set; }

    [Required]
    [StringLength ( 50 )]
    public string FirstName { get; set; }

    [Required]
    [StringLength ( 50 )]
    public string LastName { get; set; }

    [Required]
    [EmailAddress]
    [StringLength ( 100 )]
    public string Email { get; set; }

    [StringLength ( 20 )]
    public string PhoneNumber { get; set; }

    [Required]
    public DateTime HireDate { get; set; }

    [Required]
    [StringLength ( 100 )]
    public string JobTitle { get; set; }

    [ForeignKey ( "Department" )]
    public int? DepartmentId { get; set; }
    public Department Department { get; set; }

    [Required]
    [Column ( TypeName = "decimal(12,2)" )]
    public decimal Salary { get; set; }

    public string Address { get; set; }

    public DateTime? DateOfBirth { get; set; }

    [StringLength ( 10 )]
    public string Gender { get; set; }

    public string PhotoPath { get; set; }
}

public class EmployeeCreateDto
{
    [Required]
    public string FirstName { get; set; }

    [Required]
    public string LastName { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    public string PhoneNumber { get; set; }

    [Required]
    public DateTime HireDate { get; set; }

    [Required]
    public string JobTitle { get; set; }

    public int? DepartmentId { get; set; }

    [Required]
    public decimal Salary { get; set; }

    public string Address { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public string Gender { get; set; }
}

public class EmployeeUpdateDto : EmployeeCreateDto
{
    [Required]
    public int EmployeeId { get; set; }
}

public class EmployeeDetailDto
{
    public int EmployeeId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public DateTime HireDate { get; set; }
    public string JobTitle { get; set; }
    public int? DepartmentId { get; set; }
    public string DepartmentName { get; set; }
    public decimal Salary { get; set; }
    public string Address { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string Gender { get; set; }
    public string PhotoPath { get; set; }
    public int Age { get; set; }
    public int YearsOfService { get; set; }
}