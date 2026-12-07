using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    public static void PrintHeader(string title)
    {
        Console.Clear();

        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine($" {title}");
        Console.WriteLine("═══════════════════════════════════════");
    }

    public static void PrintCompanyInfo(Company company)
    {
        Console.WriteLine(
            $"[ID: {company.Id}] {company.Name} " +
            $"(сотрудников: {company.Employees.Count})");
    }

    public static void PrintEmployeeInfo(Employee employee)
    {
        string companyName = employee.Company?.Name
            ?? "Компания не указана";

        Console.WriteLine(
            $"[Emp.ID: {employee.Id}] {employee.Name} " +
            $"→ Компания: [{companyName}] (ID: {employee.CompanyId})");
    }

    public static void PrintSeparator()
    {
        Console.WriteLine("---------------------------------------");
    }

    public static void PrintMessage(string message)
    {
        Console.WriteLine(message);
    }

    public static void PrintError(string message)
    {
        Console.WriteLine($"Ошибка: {message}");
    }
}
