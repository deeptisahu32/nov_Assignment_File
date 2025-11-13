using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fare_Calculator
{
    
        public static class Pricing
        {
            public static decimal CalculateGST(decimal amount)
            {
                return amount * 0.18m;
            }

            public static bool TryGetWeekendSurcharge(DateTime rideDate, out decimal percent)
            {
                if (rideDate.DayOfWeek == DayOfWeek.Saturday || rideDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    percent = 0.10m;
                    return true;
                }
                percent = 0;
                return false;
            }

            public static decimal AddOnsCost(params string[] addOns)
            {
                decimal cost = 0;
                foreach (var addOn in addOns)
                {
                    switch (addOn.ToLower())
                    {
                        case "child-seat": cost += 50; break;
                        case "fast-tag": cost += 30; break;
                        case "priority-pickup": cost += 100; break;
                        case "extra-luggage": cost += 70; break;
                    }
                }
                return cost;
            }

            public static void TryApplyCoupon_ByValue(decimal total, decimal couponAmount)
            {
                total -= couponAmount; // No effect outside
            }

            public static void ApplyCoupon_ByRef(ref decimal total, decimal couponAmount)
            {
                total -= couponAmount; // Changes original
            }

            public static void RedeemLoyalty(ref int points, ref decimal total)
            {
                decimal redeemValue = points * 1;
                if (redeemValue > total) redeemValue = total;
                total -= redeemValue;
                points -= (int)redeemValue;
            }
        }

    
}
