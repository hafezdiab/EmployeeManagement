using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.Entities;

public class Employee
{
    public int EmployeeId { get; set; }

    [Required]
    [MaxLength(40)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(40)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [MaxLength(40)]
    public string Position { get; set; } = string.Empty;

    [Required]
    [MaxLength(40)]
    public string Department { get; set; } = string.Empty;

    [Required]
    public DateOnly EmploymentDate { get; set; }
}
