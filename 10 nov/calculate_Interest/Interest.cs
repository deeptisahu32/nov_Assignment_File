using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculate_Interest
{

    // method overloded used
    public class Interest
    {
        public void GetInterestInfo(double P,double R)
        {
            double SI = (P * R) / 100;
            Console.WriteLine("Simple Interest : " + SI);
        }

        public void GetInterestInfo(double P,double R, double T)
        {
            double SI = (P * R * T) / 100;
            Console.WriteLine("Simple Interest with Time : " + SI);
        }

        public void GetInterestInfo(double P,double R,double T, double n)
        {
            double Total_amount = P * Math.Pow((1 + (R / (n * 100))), n * T);
            double CI = Total_amount - P;
            Console.WriteLine($"Total Amount {Total_amount} and Compound Interest {CI}");
        }
    }
}
