using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System1
{
    public class Employee
    {
        public int EmpId { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public double Salary { get; set; }
        public int Experience { get; set; }

        public Employee(int empId, string name, string department, double salary, int experience)
        {
            EmpId = empId;
            Name = name;
            Department = department;
            Salary = salary;
            Experience = experience;
        }
        public override string ToString()
        {
            return $"ID : {EmpId}, Name : {Name}, Department : {Department} , Salary : {Salary}, Experience : {Experience}";
        }
    }
    internal class Program
    {

        public delegate IEnumerable<Employee> EmployeeFilter(List<Employee> employees);

        static void Main(string[] args)
        {
            List<Employee> employeesList = new List<Employee>
            {
                new Employee(1,"Akanksha","IT",60000,6),
                new Employee(2,"Deepti","HR",70000,8),
                new Employee(3,"Pranshanti","Sales",45000,2),
                new Employee(4,"Ankush","Finance",80000,4),
                new Employee(5,"Saurabh","IT",35000,2),
                new Employee(6,"Rishi","HR",67000,5),
                new Employee(7,"Rajat","Finance",70000,3),
                new Employee(8,"Jaynat","IT",45000,3),
                new Employee(9,"Sanjay","HR",80000,9),
                new Employee(10,"Deepak","Sales",35000,1)
            };

            EmployeeFilter highSalaryFilter = list => list.Where(e => e.Salary > 50000);
            EmployeeFilter itDeptFilter = list => list.Where(e => e.Department == "IT");
            EmployeeFilter experiencedFilter = list => list.Where(e => e.Experience > 5);
            EmployeeFilter nameStartsWithAFilter = list => list.Where(e => e.Name.StartsWith("A"));

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n----------------Employee Management System--------------\n");

                Console.WriteLine("Choice of All Employee ==>\n");
                Console.WriteLine("1. List All Employees");
                Console.WriteLine("\nChoices of Filter ==>\n");
                Console.WriteLine("2. Filter: Salary > 50,000");
                Console.WriteLine("3. Filter: IT Department");
                Console.WriteLine("4. Filter: Experience > 5 years");
                Console.WriteLine("5. Filter: Name starts with 'A'");
                Console.WriteLine("\nChoices of Sorting ==>\n");
                Console.WriteLine("6. Sort by Name (A-Z)");
                Console.WriteLine("7. Sort by Salary (High → Low)");
                Console.WriteLine("8. Sort by Experience (Low → High)");
                Console.WriteLine("\nChoice of Promotions ==>\n");
                Console.WriteLine("9. Promotion List (Exp > 5)");
                Console.WriteLine("10. Exit");
                Console.Write("\nEnter your choice: \n");

                int choice = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("\n------All Employees------\n");
                        employeesList.ForEach(e => Console.WriteLine(e));
                        break;

                    case 2:
                        Console.WriteLine("\n------Employees with Salary > 50,000------\n");
                        foreach (var emp in highSalaryFilter(employeesList)) Console.WriteLine(emp);
                        break;

                    case 3:
                        Console.WriteLine("\n------Employees in IT Department-----\n");
                        foreach (var emp in itDeptFilter(employeesList)) Console.WriteLine(emp);
                        break;

                    case 4:
                        Console.WriteLine("\n------Employees with Experience > 5 years-----\n");
                        foreach (var emp in experiencedFilter(employeesList)) Console.WriteLine(emp);
                        break;

                    case 5:
                        Console.WriteLine("\n------Employees whose name starts with 'A'------\n");
                        foreach (var emp in nameStartsWithAFilter(employeesList)) Console.WriteLine(emp);
                        break;

                    case 6:
                        Console.WriteLine("\n-----Sorted by Name (A-Z)-----\n");
                        foreach (var emp in employeesList.OrderBy(e => e.Name)) Console.WriteLine(emp);
                        break;

                    case 7:
                        Console.WriteLine("\n------Sorted by Salary (High - Low)------\n");
                        foreach (var emp in employeesList.OrderByDescending(e => e.Salary)) Console.WriteLine(emp);
                        break;

                    case 8:
                        Console.WriteLine("\n------Sorted by Experience (Low - High)------\n");
                        foreach (var emp in employeesList.OrderBy(e => e.Experience)) Console.WriteLine(emp);
                        break;

                    case 9:
                        Console.WriteLine("\n------Promotion List------\n");
                        var promotionList = employeesList.Where(e => e.Experience > 5);
                        foreach (var emp in promotionList) Console.WriteLine(emp);

                        break;

                    case 10:
                        exit = true;
                        Console.WriteLine("Exiting Employee Management System...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice! Please try again.");
                        break;
                }
            }
        }
    }     
}
