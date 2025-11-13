using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Fare_Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Customer & Vehicle
            Customer cust = new Customer("Aarav Sharma", "98765-43210", 50);
            Vehicle sedan = new Vehicle("Sedan", 100, 28);

            // Ride details
            Ride ride = new Ride(cust, sedan, DateTime.Now, 15.8m);

            // Compute bill
            ride.ComputeBill(out decimal subtotal, out decimal gst, out decimal total, "priority-pickup", "fast-tag", "extra-luggage");
            // Apply coupon by REF
           Pricing.ApplyCoupon_ByRef(ref total, 50);

           // Redeem loyalty points
           Pricing.RedeemLoyalty(ref cust.LoyaltyPoints, ref total);

           // Demonstrate call-by-value
           decimal demoTotal = subtotal + gst;
           Pricing.TryApplyCoupon_ByValue(demoTotal, 50);

           // Out discard example
           decimal.TryParse("123", out _);



           // Print Invoice
            Console.WriteLine("========= RideEasy Invoice =========");
            Console.WriteLine($"Date: {ride.RideDate:dd-MMM-yyyy (ddd)}");
            Console.WriteLine($"Customer: {cust.Name} ({cust.Mobile})");
            Console.WriteLine($"Vehicle: {ride.Vehicle.Type}");
            Console.WriteLine($"Distance: {ride.Distance} km");
            Console.WriteLine("Add-Ons: priority-pickup, fast-tag, extra-luggage");
            Console.WriteLine("------------------------------------");
            Console.WriteLine($"Subtotal: ₹ {subtotal:F2}");
            Console.WriteLine($"GST (18%): ₹ {gst:F2}");
            Console.WriteLine($"Total (before): ₹ {subtotal + gst:F2}");
            Console.WriteLine($"Coupon (by REF): - applied ₹50.00");
            Console.WriteLine($"Loyalty redeem: - applied up to available points");
            Console.WriteLine("------------------------------------");

            Console.WriteLine($"Final Payable: ₹ {total:F2}");
            Console.WriteLine("------------------------------------");
            Console.WriteLine($"(Demonstration) Call-by-VALUE coupon attempt did NOT change total: ₹{demoTotal:F2}");
            Console.WriteLine($"Remaining Loyalty Points: {cust.LoyaltyPoints}");
            Console.WriteLine("====================================");



        }
    }
}
