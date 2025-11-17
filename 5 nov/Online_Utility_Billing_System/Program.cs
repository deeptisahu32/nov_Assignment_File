using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Online_Utility_Billing_System
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("=== Utility Billing System ===");
            Console.Write("Enter number of customers: ");
            int n = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nCustomer {i + 1}:");
                Console.Write("Enter Customer ID: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Customer Name: ");
                string name = Console.ReadLine();

                Customer cust = new Customer(id, name);
                UtilityBilling bill = new UtilityBilling(cust);

                Console.WriteLine("Enter monthly usage readings in units : ");
                string[] inputReadings = Console.ReadLine().Split(',');
                int[] readings = Array.ConvertAll(inputReadings, int.Parse);

                int totalUsage = bill.TotalUsage(readings);

                bill.CalculateBill(totalUsage, out double total, out double tax, out double netPayable);

                // Print Invoice
                Console.WriteLine("\n--- Invoice ---");
                Console.WriteLine($"Customer: {cust.Name} (ID: {cust.CustomerID})");
                Console.WriteLine($"Total Usage: {totalUsage} units");
                Console.WriteLine($"Service Charge: ₹ {UtilityBilling.GetServiceCharge()}");


                Console.WriteLine($"Total: ₹{total:F2}");
                Console.WriteLine($"Tax (18%): ₹{tax:F2}");
                Console.WriteLine($"Net Payable: ₹{netPayable:F2}");
                Console.WriteLine("----------------");
            }


        }
    }
}
