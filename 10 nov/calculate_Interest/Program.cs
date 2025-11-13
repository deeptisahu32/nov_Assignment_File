using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculate_Interest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Interest interest = new Interest();
            interest.GetInterestInfo(3000, 4);
            interest.GetInterestInfo(3000, 4, 2);
            interest.GetInterestInfo(3000, 4, 2, 2);
            Console.ReadLine();
        }
    }
}
