
using Projectlib;
using System;

namespace ProjectConsole
{
    internal class Program
    {
        static void Main()
        {
            IEmployeeDataReader reader = new MockEmployeeDataReader();
            var processor = new PayrollProcessor(reader);

            int[] ids = { 101, 102, 103, 104, 105, 999 };

            Console.WriteLine("=== All Employee Compensation Details ===\n");

            // Print all employee details first
            foreach (var id in ids)
            {
                var emp = reader.GetEmployeeRecord(id);
                var total = processor.CalculateTotalCompensation(id);

                Console.WriteLine($"ID: {emp.Id} | Name: {emp.Name} | Role: {emp.Role} | Veteran: {emp.IsVeteran} | Total Compensation: {total:C0}");
            }

            Console.WriteLine("\n=== Search Employee by ID ===");
            Console.WriteLine("Enter Employee ID (or type 'exit' to quit):");

            // Allow user to enter ID and get details
            while (true)
            {
                Console.Write("\nEmployee ID: ");
                string input = Console.ReadLine();

                if (input?.ToLower() == "exit")
                    break;

                if (int.TryParse(input, out int id))
                {
                    var emp = reader.GetEmployeeRecord(id);
                    var total = processor.CalculateTotalCompensation(id);

                    Console.WriteLine($"\nEmployee Details:");
                    Console.WriteLine($"ID: {emp.Id}");
                    Console.WriteLine($"Name: {emp.Name}");
                    Console.WriteLine($"Role: {emp.Role}");
                    Console.WriteLine($"Veteran: {emp.IsVeteran}");
                    Console.WriteLine($"Total Compensation: {total:C0}");
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid numeric Employee ID.");
                }
            }

            Console.WriteLine("\nProgram ended.");
        }
    }
}
