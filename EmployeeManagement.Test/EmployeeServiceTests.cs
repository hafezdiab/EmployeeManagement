using Castle.Core.Logging;
using EmployeeManagement.Api.Dtos;
using EmployeeManagement.Api.Entities;
using EmployeeManagement.Api.Repositories;
using EmployeeManagement.Api.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace EmployeeManagement.Test;

[TestClass]
public class EmployeeServiceTests
{
    private Mock<IEmployeeRepository> repositoryMock = null!;
    private EmployeeService service = null!;

    [TestInitialize]
    public void Setup()
    {
        repositoryMock = new Mock<IEmployeeRepository>();
        var logger = Mock.Of<ILogger<EmployeeService>>();
        service = new EmployeeService(repositoryMock.Object, logger);
    }


    [TestMethod]
    public async Task AddAsync_ShouldReturnEmployee()
    {
        var dto = new EmployeeDto
        {
            EmployeeId = 1,
            FirstName = "Hafez",
            LastName = "Diab",
            Position = "Software Developer",
            Department = "IT",
            EmploymentDate = new DateOnly(2026, 03, 01)
        };

        repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Employee>()))
            .ReturnsAsync((Employee e) => e);

        var result = await service.AddAsync(dto);

        Assert.AreEqual("Max", result.FirstName);
        Assert.AreEqual("Muster", result.LastName);
    }
}
