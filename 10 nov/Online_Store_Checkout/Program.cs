using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Online_Store_Checkout
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Func_OverLoad func_OverLoad =new Func_OverLoad();
            func_OverLoad.Checkout(2000);
            func_OverLoad.Checkout(2000, 3);
            func_OverLoad.Checkout("Flat12");
            func_OverLoad.Checkout(2000, 3, "Flat12");
        }
    }
}
