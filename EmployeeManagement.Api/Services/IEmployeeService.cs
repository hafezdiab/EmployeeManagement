
using EmployeeManagement.Api.Dtos;
using EmployeeManagement.Api.Entities;

namespace EmployeeManagement.Api.Services
{
    public interface IEmployeeService
    {
        Task<Employee> AddAsync(EmployeeDto dto);

        Task<Employee?> GetByIdAsync(int id);

        Task<IReadOnlyList<Employee>> GetAllAsync();

        Task<Employee> UpdateAsync(int id, EmployeeDto dto);

        Task<bool> DeleteAsync(int id);
    }
}