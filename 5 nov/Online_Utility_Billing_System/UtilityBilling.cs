using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Online_Utility_Billing_System
{
    internal class UtilityBilling
    {

        public double RatePerUnit = 5.0; // Example rate per unit
        public Customer Customer;

        public UtilityBilling(Customer customer)
        {
            Customer = customer;
        }

        // Static Method: Common service charge
        public static double GetServiceCharge()
        {
            return 50.0; // Fixed service charge
        }

        // Params Method: Calculate total usage from multiple readings
        public int TotalUsage(params int[] readings)
        {

            int sum = 0;
            foreach (int r in readings)
            {
                sum += r;
            }
            return sum;

        }

        // Non-Static Method: Calculate bill using out parameters
        public void CalculateBill(int usage, out double total, out double tax, out double netPayable)
        {
            total = (usage * RatePerUnit) + GetServiceCharge();


            // Apply tax
            tax = total * 0.18; // 18% GST

            // Apply discount if usage > 500 units
            if (usage > 500)
            {
                total -= 100; // Discount ₹100
            }

            netPayable = total + tax;

        }
    }
}
