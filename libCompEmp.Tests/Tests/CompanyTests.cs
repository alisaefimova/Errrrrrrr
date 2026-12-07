using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace libCompEmp.Tests.Tests;

public class CompanyTests
{
    // Проверка создания компании и добавления её в контекст
    [Fact]
    public void AddCompany_CreatesCompanyAndAddsItToContext()
    {
        using var context = new libCompEmp.ApplicationContext();
        using var repository = new libCompEmp.Repository(context);

        // Arrange
        string companyName = "Test Company";

        // Act
        var company = repository.AddCompany(companyName);

        // Assert
        Assert.NotNull(company);
        Assert.Equal(companyName, company.Name);
        Assert.Equal(1, company.Id);
        Assert.Contains(company, context.Companies);
    }

    // Проверка автоматической нумерации компаний
    [Fact]
    public void AddCompany_CreatesCompaniesWithSequentialIds()
    {
        using var context = new libCompEmp.ApplicationContext();
        using var repository = new libCompEmp.Repository(context);

        // Act
        var company1 = repository.AddCompany("Company 1");
        var company2 = repository.AddCompany("Company 2");
        var company3 = repository.AddCompany("Company 3");

        // Assert
        Assert.NotNull(company1);
        Assert.NotNull(company2);
        Assert.NotNull(company3);

        Assert.Equal(1, company1.Id);
        Assert.Equal(2, company2.Id);
        Assert.Equal(3, company3.Id);
    }

    // Проверка получения списка компаний
    [Fact]
    public void GetCompanies_ReturnsAllCompanies()
    {
        using var context = new libCompEmp.ApplicationContext();
        using var repository = new libCompEmp.Repository(context);

        // Arrange
        repository.AddCompany("Company 1");
        repository.AddCompany("Company 2");

        // Act
        var companies = repository.GetCompanies();

        // Assert
        Assert.Equal(2, companies.Count);
    }

    // Проверка получения компании по ID
    [Fact]
    public void GetCompany_ReturnsCompanyById()
    {
        using var context = new libCompEmp.ApplicationContext();
        using var repository = new libCompEmp.Repository(context);

        // Arrange
        var company = repository.AddCompany("Test Company");
        Assert.NotNull(company);

        // Act
        var result = repository.GetCompany(company.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(company.Id, result.Id);
        Assert.Equal(company.Name, result.Name);
    }

    // Проверка обработки некорректных ID
    [Fact]
    public void GetCompany_ReturnsNullForInvalidIds()
    {
        using var context = new libCompEmp.ApplicationContext();
        using var repository = new libCompEmp.Repository(context);

        // Act
        var resultZero = repository.GetCompany(0);
        var resultNegative = repository.GetCompany(-1);

        // Assert
        Assert.Null(resultZero);
        Assert.Null(resultNegative);
    }

    // Проверка обновления компании
    [Fact]
    public void UpdateCompany_ChangesNameAndKeepsId()
    {
        using var context = new libCompEmp.ApplicationContext();
        using var repository = new libCompEmp.Repository(context);

        // Arrange
        var company = repository.AddCompany("Old Name");
        Assert.NotNull(company);

        var updatedCompany =
            new libCompEmp.Company("New Name", company.Id);

        // Act
        var result = repository.UpdateCompany(updatedCompany);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New Name", result.Name);
        Assert.Equal(company.Id, result.Id);
    }

    // Проверка удаления компании вместе с её сотрудниками
    [Fact]
    public void RemoveCompany_RemovesCompanyAndDisconnectsEmployees()
    {
        using var context = new libCompEmp.ApplicationContext();
        using var repository = new libCompEmp.Repository(context);

        // Arrange
        var company = repository.AddCompany("Test Company");
        Assert.NotNull(company);

        var employee1 = repository.AddEmployee("Ivan", company);
        var employee2 = repository.AddEmployee("Petr", company);

        Assert.NotNull(employee1);
        Assert.NotNull(employee2);

        // Act
        repository.RemoveCompany(company);

        // Assert
        Assert.DoesNotContain(company, context.Companies);
        Assert.Null(repository.GetCompany(company.Id));
        Assert.Null(employee1.Company);
        Assert.Null(employee2.Company);
        Assert.Empty(company.Employees); 
    }
}
