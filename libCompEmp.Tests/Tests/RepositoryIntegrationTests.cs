using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    // Проверка совместной работы контекста, репозитория и фабрики
    [Fact]
    public void RepositoryAndFactory_WorkTogetherCorrectly()
    {
        using var context = new libCompEmp.ApplicationContext();
        using var repository = new libCompEmp.Repository(context);

        // Arrange и Act
        var company1 = repository.AddCompany("Company 1");
        var company2 = repository.AddCompany("Company 2");

        Assert.NotNull(company1);
        Assert.NotNull(company2);

        var employee1 = repository.AddEmployee("Ivan", company1);
        var employee2 = repository.AddEmployee("Petr", company1);
        var employee3 = repository.AddEmployee("Anna", company2);

        // Assert
        Assert.NotNull(employee1);
        Assert.NotNull(employee2);
        Assert.NotNull(employee3);

        Assert.Equal(2, context.Companies.Count);

        Assert.Equal(company1.Id, employee1.CompanyId);
        Assert.Equal(company1, employee1.Company);

        Assert.Equal(company1.Id, employee2.CompanyId);
        Assert.Equal(company1, employee2.Company);

        Assert.Equal(company2.Id, employee3.CompanyId);
        Assert.Equal(company2, employee3.Company);

        Assert.Contains(company1, context.Companies);
        Assert.Contains(company2, context.Companies);

        Assert.Equal(company1, repository.GetCompany(company1.Id));
        Assert.Equal(company2, repository.GetCompany(company2.Id));

        Assert.Equal(employee1, repository.GetEmployee(employee1.Id, company1.Id));
        Assert.Equal(employee2, repository.GetEmployee(employee2.Id, company1.Id));
        Assert.Equal(employee3, repository.GetEmployee(employee3.Id, company2.Id));

        Assert.Equal(2, repository.GetEmployees(company1).Count);
        Assert.Single(repository.GetEmployees(company2));
    }

    // Проверка удаления компании вместе со всеми её сотрудниками
    [Fact]
    public void RemoveCompany_RemovesCompanyAndDisconnectsAllEmployees()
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

        int companyId = company.Id;
        int employee1Id = employee1.Id;

        // Act
        repository.RemoveCompany(company);

        // Assert
        Assert.Null(repository.GetCompany(companyId));
        Assert.Null(repository.GetEmployee(employee1Id, companyId));

        Assert.Null(employee1.Company);
        Assert.Null(employee2.Company);

        Assert.DoesNotContain(company, context.Companies);
        Assert.Empty(company.Employees);
    }
}

