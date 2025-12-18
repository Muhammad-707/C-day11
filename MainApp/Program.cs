using Infrastructure.Services;

var departmentService = new DepartmentService();
var employeeService = new EmployeeServiceService();

while (true)
{
    System.Console.WriteLine();
    System.Console.WriteLine("================Department & Employee==================");
    System.Console.WriteLine();
    System.Console.WriteLine("Choose operation: ");
    System.Console.WriteLine("1-Show all departments.");
    System.Console.WriteLine("2-Add department.");
    System.Console.WriteLine("3-Count departments.");
    System.Console.WriteLine("4-Show all employees.");
    System.Console.WriteLine("5-Add employee.");
    System.Console.WriteLine("6-Count employees.");
    System.Console.WriteLine("7-Get employee by name.");
    System.Console.WriteLine("8-Add manager to department.");
    System.Console.WriteLine("9-Delete department.");
    System.Console.WriteLine("0-Exit.");
    var a = Console.ReadLine();

    switch (a)
    {
        case "1":
        System.Console.WriteLine("==================RESULT======================");
            var departments = departmentService.GetDepartments();
            foreach (var item in departments)
            {
                if(item.Manager!=null)
                {
                    System.Console.WriteLine(item.Name+" "+item.Description+" "+"Manager: "+item.Manager.FirstName+" "+item.Manager.LastName);
                }
                else
                {
                    System.Console.WriteLine(item.Name+" "+item.Description);
                }

            }
        System.Console.WriteLine("==================RESULT======================");
            break;
        case "2":
                System.Console.WriteLine("==================RESULT======================");
            System.Console.WriteLine("Enter name for department: ");
            var name = Console.ReadLine();
            System.Console.WriteLine("Enter description: ");
            var description = Console.ReadLine();
            var dep = new Department(){Name = name, Description = description};
            departmentService.AddDepartment(dep);
                    System.Console.WriteLine("==================RESULT======================");
            break;
        case "3":
                System.Console.WriteLine("==================RESULT======================");
            var amount = departmentService.CountDepartment();
            System.Console.WriteLine("The amount of departments: "+amount);
                    System.Console.WriteLine("==================RESULT======================");
            break;
        case "4":
            break;
        case "5":
            System.Console.WriteLine("Enter firstname: ");
            var fn = Console.ReadLine();
            System.Console.WriteLine("Enter lastname: ");
            var ln = Console.ReadLine();
            System.Console.WriteLine("Enter salary: ");
            var sa = Convert.ToDecimal(Console.ReadLine());
            var emp = new Employee(){FirstName = fn, LastName = ln, Salary = sa};
            employeeService.AddEmployee(emp);
            break;
        case "6":
            break;
        case "7":
            System.Console.WriteLine("Enter firstname of employee: ");
            var ftn = Console.ReadLine();
            var employeee = employeeService.GetEmployeeByName(ftn);
            System.Console.WriteLine(employeee.FirstName+" "+employeee.LastName);
            break;
        case "8":
            System.Console.WriteLine("Enter department name to add manager.");
            var dpn = Console.ReadLine();
            var depr = departmentService.GetDeparmentByName(dpn);
            System.Console.WriteLine("Enter employee name: ");
            var empn = Console.ReadLine();
            var empl = employeeService.GetEmployeeByName(empn);
            depr.Manager = empl;
            break;
        case "9":
            System.Console.WriteLine("Enter department name to delete");
            var department_for_deleting = Console.ReadLine();
            if (department_for_deleting!=null)
            {
                departmentService.DeleteDepartment(department_for_deleting);
            }
            break;
        case "0":
            break;
    }
    
}
