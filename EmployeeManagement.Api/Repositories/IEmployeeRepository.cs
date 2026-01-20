using EmployeeManagement.Api.Entities;

namespace EmployeeManagement.Api.Repositories
{
    public interface IEmployeeRepository
    {
        Task<Employee> AddAsync(Employee employee);
        
        Task<bool> DeleteAsync(int employeeId);

        Task<IReadOnlyList<Employee>> GetAllAsync();

        Task<Employee?> GetByIdAsync(int employeeId);

        Task<Employee> UpdateAsync(Employee employee);
    }
}
