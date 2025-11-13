using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Online_Utility_Billing_System
{
    internal class Customer
    {

        public int CustomerID;
        public string Name;

        public Customer(int id, string name)
        {
            CustomerID = id;
            Name = name;
        }

    }
}
