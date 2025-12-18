using System;
using Domain.Models;

namespace Infrastructure.Services;

public class EmployeeService
{
    List<Employee> employees = new List<Employee>();

    public List<Employee> GetEmployees()
    {
        return employees;
    }

    public void AddEmployees(Employee employee)
    {
        employees.Add(employee);
        System.Console.WriteLine("Employee added successfully!");
    }

    public int CountEmployees()
    {
        return employees.Count;
    }

    public Employee GetEmployeeByName(string firstname)
    {
        var em = new Employee();
        foreach (var item in employees)
        {
            if (item.FirstName == firstname)
            {
                em = item;
            }
        }
        return em;
    }
}
