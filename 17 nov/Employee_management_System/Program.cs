using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_management_System
{
    public class Employee
    {
        public int EmpId {  get; set; }
        public string Name { get; set; }
        public string Department {  get; set; }
        public double Salary {  get; set; }
        public int Experience {  get; set; }

        public Employee(int empId,string name,string department,double salary,int experience)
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
        static void Main(string[] args)
        {
            List<Employee> EmployeeList = new List<Employee>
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

            Console.WriteLine("---------Displaying Employee List---------\n");
            EmployeeList.ForEach(e => Console.WriteLine(e));

            Console.WriteLine("\n--------Showing Filters Results---------\n");

            var HighSalary = EmployeeList.Where(e => e.Salary > 50000);
            var ITEmployee = EmployeeList.Where(e => e.Department == "IT");
            var experienceEmployee = EmployeeList.Where(e => e.Experience > 5);
            var NameStartWithAEmployee = EmployeeList.Where(e => e.Name.StartsWith("A"));

            Console.WriteLine("\nEmployee With Salary>50000 ==>\n");
            foreach (var employee in HighSalary)
                Console.WriteLine(employee);
            Console.WriteLine("\nEmployee in IT Department ==>\n");
            foreach(var employee in ITEmployee)
                Console.WriteLine(employee);
            Console.WriteLine("\nEmployee With More then 5 Years Experience ==>\n");
            foreach(var employee in experienceEmployee)
                Console.WriteLine(employee);
            Console.WriteLine("\nEmployee Whose name start with A ==>\n");
            foreach(var employee in NameStartWithAEmployee)
                Console.WriteLine(employee);

            Console.WriteLine("\nShowing Sorted Result ==>\n");

            Console.WriteLine("\nEmployee Sort by Name (A-Z)==>\n");
            var SortByName= EmployeeList.OrderBy(e => e.Name);
            foreach (var employee in SortByName)
                Console.WriteLine(employee);

            Console.WriteLine("\nEmployee Sort by Salary (High-Low) ==>\n");
            var SortBySalary = EmployeeList.OrderByDescending(e => e.Salary);
            foreach(var employee in SortBySalary)
                Console.WriteLine(employee);

            Console.WriteLine("\nEmployee Sort by Experience (Low-High) ==>\n");
            var SortByExperience=EmployeeList.OrderBy(e => e.Experience);
            foreach(var employee in SortByExperience)
                Console.WriteLine(employee);

            Console.WriteLine("\nDisplaying Employee Who have more than 5 years Experience they got promotions =>\n");

            var PromotionList = EmployeeList.Where(e => e.Experience > 5);
            foreach (var employee in PromotionList)
                Console.WriteLine(employee);

        }
    }
}
