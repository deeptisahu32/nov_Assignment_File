using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fare_Calculator
{
    internal class Customer
    {
        
            public String Name;
            public String Mobile;
            public int LoyaltyPoints;

            public Customer(string name, string mobile, int loyaltypoints)
            {
                Name = name;
                Mobile = mobile;
                LoyaltyPoints = loyaltypoints;
            }
        
        
    }
}
