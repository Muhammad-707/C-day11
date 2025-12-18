using System;

namespace Infrastructure.Services;

public class DepartmentService
{
    List<Department> departments = new List<Department>();

    public List<Department> GetDepartments()
    {
        return departments;
    }

    public void AddDepartment(Department department)
    {
        departments.Add(department);
        System.Console.WriteLine("Department added successfully!");
    }

    public int CountDepartment()
    {
        return departments.Count;
    }
    public Department GetDeparmentByName(string name)
    {
        var em = new Department();
        foreach (var item in departments)
        {
            if (item.Name == name)
            {
                em = item;
            }
        }
        return em;
    }

    public void Update(string name, string newName, string newDescription)
    {
        var dt = GetDeparmentByName(name);
        dt.Name = newName;
        dt.Description = newDescription;
    }


    public void DeleteDepartment(string name)
    {
        for(int i = 0; i<departments.Count; i++)
        {
            if (departments[i].Name == name)
            {
                departments.RemoveAt(i);
            }
            else
            {
                System.Console.WriteLine($"the department with name {name} not found!");
            }

            // departments.RemoveAll(d=>d.Name==name);
        }
    }
}
