using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly EmployeeManagementDbContext context;
    private readonly ILogger<EmployeeRepository> logger;

    public EmployeeRepository(EmployeeManagementDbContext context, ILogger<EmployeeRepository> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    public async Task<Employee?> GetByIdAsync(int employeeId)
        => await context.Employees.AsNoTracking()
            .SingleOrDefaultAsync(e => e.EmployeeId == employeeId);

    public async Task<IReadOnlyList<Employee>> GetAllAsync()
        => await context.Employees.AsNoTracking()
            .OrderBy(e => e.LastName)
            .ThenBy(e => e.FirstName)
            .ToListAsync();

    public async Task<Employee> AddAsync(Employee employee)
    {
        context.Employees.Add(employee);
        await context.SaveChangesAsync();
        logger.LogInformation("Employee {EmployeeId} created", employee.EmployeeId);
        return employee;
    }

    public async Task<Employee> UpdateAsync(Employee employee)
    {
        var exists = await context.Employees.AnyAsync(e => e.EmployeeId == employee.EmployeeId);
        if (!exists) throw new EntityNotFoundException(nameof(Employee), employee.EmployeeId);

        context.Employees.Update(employee);
        await context.SaveChangesAsync();
        logger.LogInformation("Employee {EmployeeId} updated", employee.EmployeeId);
        return employee;
    }

    public async Task<bool> DeleteAsync(int employeeId)
    {
        var employee = await context.Employees.SingleOrDefaultAsync(e => e.EmployeeId == employeeId);
        if (employee == null) return false;

        context.Employees.Remove(employee);
        await context.SaveChangesAsync();
        logger.LogInformation("Employee {EmployeeId} deleted", employeeId);
        return true;
    }
}

public class EntityNotFoundException : Exception
{
    public EntityNotFoundException(string entityName, object key)
        : base($"{entityName} with key '{key}' was not found.")
    {
    }
}
