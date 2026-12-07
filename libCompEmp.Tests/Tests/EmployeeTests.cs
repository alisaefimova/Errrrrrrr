using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    // Проверка добавления сотрудника по объекту компании
    [Fact]
    public void AddEmployee_CreatesEmployeeAndAddsItToCompany()
    {
        using var context = new libCompEmp.ApplicationContext();
        using var repository = new libCompEmp.Repository(context);

        // Arrange
        var company = repository.AddCompany("Test Company");
        Assert.NotNull(company);

        // Act
        var employee = repository.AddEmployee("Ivan", company);

        // Assert
        Assert.NotNull(employee);
        Assert.Equal("Ivan", employee.Name);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Equal(company, employee.Company);
        Assert.Contains(employee, company.Employees);
    }

    // Проверка добавления сотрудника по ID компании
    [Fact]
    public void AddEmployee_CreatesEmployeeByCompanyId()
    {
        using var context = new libCompEmp.ApplicationContext();
        using var repository = new libCompEmp.Repository(context);

        // Arrange
        var company = repository.AddCompany("Test Company");
        Assert.NotNull(company);

        // Act
        var employee = repository.AddEmployee("Petrov", company.Id);

        // Assert
        Assert.NotNull(employee);
        Assert.Equal("Petrov", employee.Name);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Equal(company, employee.Company);
        Assert.Contains(employee, company.Employees);
    }

    // Проверка автоматической нумерации сотрудников
    [Fact]
    public void AddEmployee_AssignsSequentialIds()
    {
        using var context = new libCompEmp.ApplicationContext();
        using var repository = new libCompEmp.Repository(context);

        // Arrange
        var company = repository.AddCompany("Test Company");
        Assert.NotNull(company);

        // Act
        var employee1 = repository.AddEmployee("Ivan", company);
        var employee2 = repository.AddEmployee("Petr", company);

        // Assert
        Assert.NotNull(employee1);
        Assert.NotNull(employee2);
        Assert.Equal(1, employee1.Id);
        Assert.Equal(2, employee2.Id);
    }

    // Проверка получения списка сотрудников компании
    [Fact]
    public void GetEmployees_ReturnsAllEmployeesOfCompany()
    {
        using var context = new libCompEmp.ApplicationContext();
        using var repository = new libCompEmp.Repository(context);

        // Arrange
        var company = repository.AddCompany("Test Company");
        Assert.NotNull(company);

        repository.AddEmployee("Ivan", company);
        repository.AddEmployee("Petr", company);

        // Act
        var employees = repository.GetEmployees(company);

        // Assert
        Assert.Equal(2, employees.Count);
    }

    // Проверка получения сотрудника по ID
    [Fact]
    public void GetEmployee_ReturnsEmployeeByIds()
    {
        using var context = new libCompEmp.ApplicationContext();
        using var repository = new libCompEmp.Repository(context);

        // Arrange
        var company = repository.AddCompany("Test Company");
        Assert.NotNull(company);

        var employee = repository.AddEmployee("Ivan", company);
        Assert.NotNull(employee);

        // Act
        var result = repository.GetEmployee(employee.Id, company.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(employee.Id, result.Id);
        Assert.Equal(employee.Name, result.Name);
    }

    // Проверка обработки некорректных ID
    [Fact]
    public void GetEmployee_ReturnsNullForInvalidIds()
    {
        using var context = new libCompEmp.ApplicationContext();
        using var repository = new libCompEmp.Repository(context);

        // Arrange
        var company = repository.AddCompany("Test Company");
        Assert.NotNull(company);

        var employee = repository.AddEmployee("Ivan", company);
        Assert.NotNull(employee);

        // Act
        var resultZeroEmployee = repository.GetEmployee(0, company.Id);
        var resultZeroCompany = repository.GetEmployee(employee.Id, 0);
        var resultNegative = repository.GetEmployee(-1, -1);

        // Assert
        Assert.Null(resultZeroEmployee);
        Assert.Null(resultZeroCompany);
        Assert.Null(resultNegative);
    }

    // Проверка обновления сотрудника
    [Fact]
    public void UpdateEmployee_ChangesNameAndKeepsId()
    {
        using var context = new libCompEmp.ApplicationContext();
        using var repository = new libCompEmp.Repository(context);

        // Arrange
        var company = repository.AddCompany("Test Company");
        Assert.NotNull(company);

        var employee = repository.AddEmployee("Ivan", company);
        Assert.NotNull(employee);

        var updatedEmployee =
            new libCompEmp.Employee("New Name", employee.Id, company.Id);

        // Act
        var result = repository.UpdateEmployee(updatedEmployee, company);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New Name", result.Name);
        Assert.Equal(employee.Id, result.Id);
    }

    // Проверка удаления сотрудника из компании
    [Fact]
    public void RemoveEmployee_RemovesEmployeeFromCompany()
    {
        using var context = new libCompEmp.ApplicationContext();
        using var repository = new libCompEmp.Repository(context);

        // Arrange
        var company = repository.AddCompany("Test Company");
        Assert.NotNull(company);

        var employee = repository.AddEmployee("Ivan", company);
        Assert.NotNull(employee);

        // Act
        repository.RemoveEmployee(employee, company);

        // Assert
        Assert.DoesNotContain(employee, company.Employees);
        Assert.Null(employee.Company);
    }

    // Проверка обработки несуществующей компании
    [Fact]
    public void AddEmployee_ReturnsNullForUnknownCompany()
    {
        using var context = new libCompEmp.ApplicationContext();
        using var repository = new libCompEmp.Repository(context);

        // Act
        var employee = repository.AddEmployee("Ivan", 999);

        // Assert
        Assert.Null(employee);
    }
}
