using EmployeeManagement.Api.Entities;
using EmployeeManagement.Api.Repositories;
using EmployeeManagement.Api.Dtos;

namespace EmployeeManagement.Api.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repo;
    private readonly ILogger<EmployeeService> _logger;

    public EmployeeService(IEmployeeRepository repo, ILogger<EmployeeService> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Employee> AddAsync(EmployeeDto dto)
    {
        var employee = new Employee
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Position = dto.Position,
            Department = dto.Department,
            EmploymentDate = dto.EmploymentDate
        };
        return await _repo.AddAsync(employee);
    }

    public async Task<Employee?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);

    public async Task<IReadOnlyList<Employee>> GetAllAsync() => await _repo.GetAllAsync();

    public async Task<Employee> UpdateAsync(int id, EmployeeDto dto)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null) throw new EntityNotFoundException(nameof(Employee), id);

        existing.FirstName = dto.FirstName;
        existing.LastName = dto.LastName;
        existing.Position = dto.Position;
        existing.Department = dto.Department;
        existing.EmploymentDate = dto.EmploymentDate;

        return await _repo.UpdateAsync(existing);
    }

    public async Task<bool> DeleteAsync(int id)
        => await _repo.DeleteAsync(id);
}

