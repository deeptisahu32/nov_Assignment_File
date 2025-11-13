using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fare_Calculator
{
    internal class Ride
    {

        public Customer Customer;
        public Vehicle Vehicle;
        public DateTime RideDate;
        public decimal Distance;

        public Ride(Customer customer, Vehicle vehicle, DateTime rideDate, decimal distance)
        {
            Customer = customer;

            Vehicle = vehicle;
            RideDate = rideDate;
            Distance = distance;
        }

        public void ComputeBill(out decimal subtotal, out decimal gst, out decimal total, params string[] addOns)
        {
            subtotal = Vehicle.BaseFare + (Vehicle.PerKmRate * Distance) + Pricing.AddOnsCost(addOns);

            if (Pricing.TryGetWeekendSurcharge(RideDate, out decimal surchargePercent))
            {
                subtotal += subtotal * surchargePercent;
            }

            gst = Pricing.CalculateGST(subtotal);
            total = subtotal + gst;

        }
    }
}
