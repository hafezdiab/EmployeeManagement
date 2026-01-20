using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.Dtos
{
    public class EmployeeDto
    {
        public int EmployeeId { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public string Position { get; set; } = string.Empty;

        [Required]
        public string Department { get; set; } = string.Empty;

        [Required]
        public DateOnly EmploymentDate { get; set; }
    }
}
