using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Online_Store_Checkout
{
    public class Func_OverLoad
    {
        public void Checkout(int Price)
        {
            Console.WriteLine("Product_Price : " + Price);
        }
        public void Checkout(int Price, int Quantity)
        {
            Console.WriteLine($"Product Price : {Price} and Product Quantity {Quantity}");
        }
        public void Checkout(string CouponCode)
        {
            Console.WriteLine($"Coupon Appply : {CouponCode}");
        }
        public void Checkout(int Price, int Quantity, string CouponCode)
        {
            int total = Price * Quantity;
            Console.WriteLine($"Total price for {Quantity} items: {total} with coupon: {CouponCode}");
        }
    }
}
