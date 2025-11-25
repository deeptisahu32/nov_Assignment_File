using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projectlib
{

    public class EmployeeRecord
    {
        public int Id { get; set; }            
        public string Name { get; set; } = ""; 
        public string Role { get; set; } = "";
        public bool IsVeteran { get; set; }
    }
    public interface IEmployeeDataReader
    {
        EmployeeRecord GetEmployeeRecord(int EmployeeId);
    }
    public class MockEmployeeDataReader : IEmployeeDataReader
    {
        private static readonly Dictionary<int, EmployeeRecord> employee = new Dictionary<int, EmployeeRecord>
        {

            [101] = new EmployeeRecord { Id = 101, Name = "Asha", Role = "Manager", IsVeteran = true },
            [102] = new EmployeeRecord { Id = 102, Name = "Ravi", Role = "Manager", IsVeteran = false },
            [103] = new EmployeeRecord { Id = 103, Name = "Neha", Role = "Developer", IsVeteran = false },
            [104] = new EmployeeRecord { Id = 104, Name = "Kiran", Role = "Intern", IsVeteran = false },
            [105] = new EmployeeRecord { Id = 105, Name = "Meera", Role = "Designer", IsVeteran = true },

        };
        public EmployeeRecord GetEmployeeRecord(int EmployeeId)
        {
            if (employee.TryGetValue(EmployeeId, out var record))
                return record;


            // Default “unknown” record if not found
            return new EmployeeRecord
            {
                Id = EmployeeId,
                Name = "Unknown",
                Role = "Unknown",
                IsVeteran = false
            };

        }
    }

    public class PayrollProcessor
    {
        private readonly IEmployeeDataReader employeeDataReader;
        private static readonly Dictionary<int, decimal> BaseSalaries = new Dictionary<int, decimal>
        {

            [101] = 65_000m,
            [102] = 120_000m,
            [103] = 90_000m,
            [104] = 30_000m,
            [105] = 80_000m,

        };
        public PayrollProcessor(IEmployeeDataReader reader)
        {
            employeeDataReader = reader ?? throw new ArgumentNullException(nameof(reader));
        }
        public decimal CalculateTotalCompensation(int EmployeeId)
        {
            var employee=employeeDataReader.GetEmployeeRecord(EmployeeId);

            decimal basesalary;

            if (!BaseSalaries.TryGetValue(EmployeeId, out basesalary))
                basesalary = 0m;


            decimal bonus = 0m;


            if (employee.Role == "Manager" && employee.IsVeteran)
            {
                bonus = 10_000m;
            }

            else if (employee.Role == "Manager" && !employee.IsVeteran)
            {
                bonus = 5_000m;
            }
            else if (employee.Role == "Developer")
            {
                bonus = 2_000m;
            }
            else if (employee.Role == "Intern")
            {
                bonus = 500m;
            }

            return basesalary + bonus;
        }
    }
}
