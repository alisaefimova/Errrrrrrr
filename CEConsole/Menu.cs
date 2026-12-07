using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repository;

    public Menu()
    {
        _repository = AppContextInitializer.CreateRepository();
    }

    public void Run()
    {
        bool isRunning = true;

        while (isRunning)
        {
            ViewUtils.PrintHeader("ГЛАВНОЕ МЕНЮ");

            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");

            ViewUtils.PrintSeparator();

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    CompanyMenu();
                    break;

                case 2:
                    EmployeeMenu();
                    break;

                case 3:
                    ShowAllData();
                    break;

                case 4:
                    ClearAllData();
                    break;

                case 5:
                    isRunning = false;
                    ViewUtils.PrintMessage("Работа приложения завершена.");
                    break;

                default:
                    ViewUtils.PrintError("Такого пункта меню нет.");
                    Pause();
                    break;
            }
        }
    }

    private void CompanyMenu()
    {
        bool back = false;

        while (!back)
        {
            ViewUtils.PrintHeader("УПРАВЛЕНИЕ КОМПАНИЯМИ");

            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать список компаний");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад");

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    AddCompany();
                    break;

                case 2:
                    ShowCompanies();
                    break;

                case 3:
                    UpdateCompany();
                    break;

                case 4:
                    RemoveCompany();
                    break;

                case 5:
                    back = true;
                    break;

                default:
                    ViewUtils.PrintError("Такого пункта меню нет.");
                    Pause();
                    break;
            }
        }
    }

    private void AddCompany()
    {
        ViewUtils.PrintHeader("ДОБАВЛЕНИЕ КОМПАНИИ");

        string? name = ConsoleInput.ReadString("Введите название компании: ");

        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Название компании не может быть пустым.");
            Pause();
            return;
        }

        try
        {
            Company? company = _repository.AddCompany(name.Trim());

            if (company is null)
            {
                ViewUtils.PrintError("Не удалось создать компанию.");
            }
            else
            {
                ViewUtils.PrintMessage("Компания успешно добавлена.");
                ViewUtils.PrintCompanyInfo(company);
            }
        }
        catch (ArgumentException ex)
        {
            ViewUtils.PrintError(ex.Message);
        }

        Pause();
    }

    private void ShowCompanies()
    {
        ViewUtils.PrintHeader("СПИСОК КОМПАНИЙ");

        List<Company> companies = _repository.GetCompanies();

        if (companies.Count == 0)
        {
            ViewUtils.PrintMessage("Компаний пока нет.");
        }
        else
        {
            foreach (Company company in companies)
            {
                ViewUtils.PrintCompanyInfo(company);
            }
        }

        Pause();
    }

    private void UpdateCompany()
    {
        ViewUtils.PrintHeader("ОБНОВЛЕНИЕ КОМПАНИИ");

        int id = ConsoleInput.ReadInt("Введите ID компании: ");

        if (id <= 0)
        {
            ViewUtils.PrintError("ID должен быть положительным числом.");
            Pause();
            return;
        }

        Company? company = _repository.GetCompany(id);

        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Pause();
            return;
        }

        string? newName = ConsoleInput.ReadString("Введите новое название: ");

        if (string.IsNullOrWhiteSpace(newName))
        {
            ViewUtils.PrintError("Название не может быть пустым.");
            Pause();
            return;
        }

        company.Name = newName.Trim();

        Company? updated = _repository.UpdateCompany(company);

        if (updated is null)
        {
            ViewUtils.PrintError("Не удалось обновить компанию.");
        }
        else
        {
            ViewUtils.PrintMessage("Компания успешно обновлена.");
        }

        Pause();
    }

    private void RemoveCompany()
    {
        ViewUtils.PrintHeader("УДАЛЕНИЕ КОМПАНИИ");

        int id = ConsoleInput.ReadInt("Введите ID компании: ");

        if (id <= 0)
        {
            ViewUtils.PrintError("ID должен быть положительным числом.");
            Pause();
            return;
        }

        Company? company = _repository.GetCompany(id);

        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Pause();
            return;
        }

        ViewUtils.PrintCompanyInfo(company);

        if (!ConsoleInput.Confirm("Удалить компанию и всех её сотрудников? (y/n): "))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            Pause();
            return;
        }

        _repository.RemoveCompany(company);

        ViewUtils.PrintMessage("Компания и связанные сотрудники удалены.");
        Pause();
    }

    private void EmployeeMenu()
    {
        bool back = false;

        while (!back)
        {
            ViewUtils.PrintHeader("УПРАВЛЕНИЕ СОТРУДНИКАМИ");

            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать сотрудников");
            Console.WriteLine("3. Обновить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад");

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    AddEmployee();
                    break;

                case 2:
                    ShowEmployees();
                    break;

                case 3:
                    UpdateEmployee();
                    break;

                case 4:
                    RemoveEmployee();
                    break;

                case 5:
                    back = true;
                    break;

                default:
                    ViewUtils.PrintError("Такого пункта меню нет.");
                    Pause();
                    break;
            }
        }
    }

    private void AddEmployee()
    {
        ViewUtils.PrintHeader("ДОБАВЛЕНИЕ СОТРУДНИКА");

        int companyId = ConsoleInput.ReadInt("Введите ID компании: ");

        if (companyId <= 0)
        {
            ViewUtils.PrintError("ID компании должен быть положительным.");
            Pause();
            return;
        }

        Company? company = _repository.GetCompany(companyId);

        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Pause();
            return;
        }

        string? name = ConsoleInput.ReadString("Введите имя сотрудника: ");

        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Имя сотрудника не может быть пустым.");
            Pause();
            return;
        }

        try
        {
            Employee? employee = _repository.AddEmployee(name.Trim(), company);

            if (employee is null)
            {
                ViewUtils.PrintError("Не удалось добавить сотрудника.");
            }
            else
            {
                ViewUtils.PrintMessage("Сотрудник успешно добавлен.");
                ViewUtils.PrintEmployeeInfo(employee);
            }
        }
        catch (ArgumentException ex)
        {
            ViewUtils.PrintError(ex.Message);
        }

        Pause();
    }

    private void ShowEmployees()
    {
        ViewUtils.PrintHeader("СПИСОК СОТРУДНИКОВ");

        List<Company> companies = _repository.GetCompanies();

        if (companies.Count == 0)
        {
            ViewUtils.PrintMessage("Компаний пока нет.");
            Pause();
            return;
        }

        foreach (Company company in companies)
        {
            ViewUtils.PrintMessage($"Компания: {company.Name} (ID: {company.Id})");

            List<Employee> employees = _repository.GetEmployees(company);

            if (employees.Count == 0)
            {
                ViewUtils.PrintMessage("Сотрудников нет.");
            }
            else
            {
                foreach (Employee employee in employees)
                {
                    ViewUtils.PrintEmployeeInfo(employee);
                }
            }

            ViewUtils.PrintSeparator();
        }

        Pause();
    }

    private void UpdateEmployee()
    {
        ViewUtils.PrintHeader("ОБНОВЛЕНИЕ СОТРУДНИКА");

        int companyId = ConsoleInput.ReadInt("Введите ID компании: ");

        if (companyId <= 0)
        {
            ViewUtils.PrintError("ID компании должен быть положительным.");
            Pause();
            return;
        }

        Company? company = _repository.GetCompany(companyId);

        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Pause();
            return;
        }

        int employeeId = ConsoleInput.ReadInt("Введите ID сотрудника: ");

        if (employeeId <= 0)
        {
            ViewUtils.PrintError("ID сотрудника должен быть положительным.");
            Pause();
            return;
        }

        Employee? employee = _repository.GetEmployee(employeeId, companyId);

        if (employee is null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            Pause();
            return;
        }

        string? newName = ConsoleInput.ReadString("Введите новое имя: ");

        if (string.IsNullOrWhiteSpace(newName))
        {
            ViewUtils.PrintError("Имя не может быть пустым.");
            Pause();
            return;
        }

        employee.Name = newName.Trim();

        Employee? updated = _repository.UpdateEmployee(employee, company);

        if (updated is null)
        {
            ViewUtils.PrintError("Не удалось обновить сотрудника.");
        }
        else
        {
            ViewUtils.PrintMessage("Сотрудник успешно обновлён.");
        }

        Pause();
    }

    private void RemoveEmployee()
    {
        ViewUtils.PrintHeader("УДАЛЕНИЕ СОТРУДНИКА");

        int companyId = ConsoleInput.ReadInt("Введите ID компании: ");

        if (companyId <= 0)
        {
            ViewUtils.PrintError("ID компании должен быть положительным.");
            Pause();
            return;
        }

        Company? company = _repository.GetCompany(companyId);

        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Pause();
            return;
        }

        int employeeId = ConsoleInput.ReadInt("Введите ID сотрудника: ");

        if (employeeId <= 0)
        {
            ViewUtils.PrintError("ID сотрудника должен быть положительным.");
            Pause();
            return;
        }

        Employee? employee = _repository.GetEmployee(employeeId, companyId);

        if (employee is null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            Pause();
            return;
        }

        ViewUtils.PrintEmployeeInfo(employee);

        if (!ConsoleInput.Confirm("Удалить сотрудника? (y/n): "))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            Pause();
            return;
        }

        _repository.RemoveEmployee(employee, company);

        ViewUtils.PrintMessage("Сотрудник успешно удалён.");
        Pause();
    }

    private void ShowAllData()
    {
        ViewUtils.PrintHeader("ПРОСМОТР ДАННЫХ");

        List<Company> companies = _repository.GetCompanies();

        ViewUtils.PrintMessage($"Всего компаний: {companies.Count}");
        ViewUtils.PrintSeparator();

        if (companies.Count == 0)
        {
            ViewUtils.PrintMessage("Данные отсутствуют.");
        }

        foreach (Company company in companies)
        {
            ViewUtils.PrintCompanyInfo(company);

            List<Employee> employees = _repository.GetEmployees(company);

            foreach (Employee employee in employees)
            {
                ViewUtils.PrintEmployeeInfo(employee);
            }

            ViewUtils.PrintSeparator();
        }

        Pause();
    }

    private void ClearAllData()
    {
        ViewUtils.PrintHeader("ОЧИСТКА ВСЕХ ДАННЫХ");

        if (!ConsoleInput.Confirm("Вы действительно хотите удалить все данные? (y/n): "))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            Pause();
            return;
        }

        _repository.Context.Companies.Clear();

        ViewUtils.PrintMessage("Все данные успешно очищены.");
        Pause();
    }

    private static void Pause()
    {
        Console.WriteLine();
        Console.Write("Нажмите Enter, чтобы продолжить...");
        Console.ReadLine();
    }
}
