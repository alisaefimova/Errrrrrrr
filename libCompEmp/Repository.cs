using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace libCompEmp;

public class Repository : IRepository, IDisposable
{
    public ApplicationContext Context { get; }

    private readonly CEFactory? _factory;
    private bool _disposed;

    public Repository(ApplicationContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
        _factory = new CEFactory(this);
    }

    // Добавление компании
    public Company? AddCompany(string companyName)
    {
        ThrowIfDisposed();

        if (_factory is null)
            return null;

        return _factory.CreateCompany(companyName);
    }

    // Замена списка компаний
    public int AddCompanies(List<Company> companieslist)
    {
        ThrowIfDisposed();

        if (companieslist is null)
            throw new ArgumentNullException(nameof(companieslist));

        Context.Companies.Clear();

        foreach (Company company in companieslist)
        {
            Context.Companies.Add(company);
        }

        return companieslist.Count;
    }

    // Обновление компании
    public Company? UpdateCompany(Company company)
    {
        ThrowIfDisposed();

        if (company is null)
            throw new ArgumentNullException(nameof(company));

        if (string.IsNullOrWhiteSpace(company.Name))
            throw new ArgumentException("Invalid company name.", nameof(company));

        Company? existingCompany = GetCompany(company.Id);

        if (existingCompany is null)
            return null;

        existingCompany.Name = company.Name;

        return existingCompany;
    }

    // Удаление компании
    public void RemoveCompany(Company company)
    {
        ThrowIfDisposed();

        if (company is null)
            return;

        foreach (Employee employee in company.Employees)
        {
            employee.Company = null;
        }

        company.Employees.Clear();
        Context.Companies.Remove(company);
    }

    // Получение всех компаний
    public List<Company> GetCompanies()
    {
        ThrowIfDisposed();

        return Context.Companies.ToList();
    }

    // Получение компании по ID
    public Company? GetCompany(int id)
    {
        ThrowIfDisposed();

        if (id <= 0)
            return null;

        return Context.Companies.FirstOrDefault(c => c.Id == id);
    }

    // Добавление сотрудника по объекту компании
    public Employee? AddEmployee(string employeeName, Company company)
    {
        ThrowIfDisposed();

        if (_factory is null || company is null)
            return null;

        if (string.IsNullOrWhiteSpace(employeeName))
            return null;

        return _factory.CreateEmployee(employeeName, company);
    }

    // Добавление сотрудника по ID компании
    public Employee? AddEmployee(string employeeName, int companyId)
    {
        ThrowIfDisposed();

        if (_factory is null)
            return null;

        if (string.IsNullOrWhiteSpace(employeeName))
            return null;

        Company? company = GetCompany(companyId);

        if (company is null)
            return null;

        return _factory.CreateEmployee(employeeName, companyId);
    }

    // Замена списка сотрудников
    public int AddEmployees(List<Employee> emplist, Company company)
    {
        ThrowIfDisposed();

        if (company is null)
            throw new ArgumentNullException(nameof(company));

        if (emplist is null)
            throw new ArgumentNullException(nameof(emplist));

        company.Employees.Clear();

        foreach (Employee employee in emplist)
        {
            employee.Company = company;
            employee.CompanyId = company.Id;
            company.Employees.Add(employee);
        }

        return emplist.Count;
    }

    // Обновление сотрудника
    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        ThrowIfDisposed();

        if (employee is null)
            throw new ArgumentNullException(nameof(employee));

        if (company is null)
            throw new ArgumentNullException(nameof(company));

        Employee? existingEmployee = GetEmployee(employee.Id, company.Id);

        if (existingEmployee is null)
            return null;

        existingEmployee.Name = employee.Name;

        return existingEmployee;
    }

    // Удаление сотрудника
    public void RemoveEmployee(Employee employee, Company company)
    {
        ThrowIfDisposed();

        if (employee is null || company is null)
            return;

        Employee? existingEmployee = GetEmployee(employee.Id, company.Id);

        if (existingEmployee is null)
            return;

        existingEmployee.Company = null;
        company.Employees.Remove(existingEmployee);
    }

    // Получение сотрудников компании
    public List<Employee> GetEmployees(Company company)
    {
        ThrowIfDisposed();

        if (company is null)
            return new List<Employee>();

        return company.Employees.ToList();
    }

    // Получение сотрудника по ID
    public Employee? GetEmployee(int employeeId, int companyId)
    {
        ThrowIfDisposed();

        if (employeeId <= 0 || companyId <= 0)
            return null;

        Company? company = GetCompany(companyId);

        if (company is null)
            return null;

        return company.Employees.FirstOrDefault(e => e.Id == employeeId);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(Repository));
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        _factory?.Dispose();

        GC.SuppressFinalize(this);
    }
}
