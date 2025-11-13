using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_Order_Management
{
    public class Order
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Order order = new Order();

            //user define
            //Console.WriteLine("Enter Order Details => OrderId,CustomerName,TotalAmount");
            //order.OrderId=Convert.ToInt32(Console.ReadLine());
            //order.CustomerName=Console.ReadLine();
            //order.TotalAmount=Convert.ToDecimal(Console.ReadLine());


            ArrayList orderList=new ArrayList();
            orderList.Add(new Order { OrderId = 1, CustomerName = "Rakesh", TotalAmount = 1200m });
            orderList.Add(new Order { OrderId = 2, CustomerName = "Shyam", TotalAmount = 2300m });
            orderList.Add(new Order { OrderId = 3, CustomerName = "Radhe", TotalAmount = 1000m });
            orderList.Add(new Order { OrderId = 4, CustomerName = "Komal", TotalAmount = 1200m });


            while (true)
            {
                Console.WriteLine("\nOrder details options: ");
                Console.WriteLine("1. Allow adding new orders dynamically.");
                Console.WriteLine("2. Display all current orders.");
                Console.WriteLine("3. Search an order by Order ID.");
                Console.WriteLine("4. Remove an order by Order ID.");
                Console.WriteLine("5. Show the total number of orders.");
                Console.WriteLine("6. Sort orders by amount and display them.");
                Console.WriteLine("7. Reverse the list to show the latest orders first.");
                Console.WriteLine("8. Exit");

                Console.WriteLine("\n Enter your choice");
                int Choice = Convert.ToInt32(Console.ReadLine());

                switch(Choice)
                {
                    case 1:
                        Console.WriteLine("\nAllow adding new orders dynamically");
                        Console.WriteLine("\nEnter Order details => OrderId,CustomerName,TotalAmount");
                        order.OrderId = Convert.ToInt32(Console.ReadLine());
                        order.CustomerName = Console.ReadLine();
                        order.TotalAmount = Convert.ToDecimal(Console.ReadLine());
                        orderList.Add(order);
                        break;
                    case 2:
                        Console.WriteLine("\nDisplay All orders");
                        foreach (Order item in orderList)
                        {
                            Console.WriteLine($"OrderId:{item.OrderId},CustomerName:{item.CustomerName},Totalamount:{item.TotalAmount}");
                        }
                        break;
                    case 3:
                        Console.WriteLine("\nSearch an order by Order Id");
                        int Searchid=Convert.ToInt32(Console.ReadLine());
                        Order foundorder = null;
                        foreach (Order order1 in orderList)
                        {
                            if (order1.OrderId == Searchid)
                            {
                                foundorder = order1;
                                break;
                            }
                                
                        }
                        if(foundorder != null)
                        {
                            Console.WriteLine($"Found OrderDetails => OrderId: {foundorder.OrderId},CustomerName: {foundorder.CustomerName},TotalAmount: {foundorder.TotalAmount}");
                        }
                        else
                        {
                            Console.WriteLine("Order is not found ");
                        }
                        break;
                    case 4:
                        Console.WriteLine("\n enter order id for Remove order by order id");
                        int removeid=Convert.ToInt32(Console.ReadLine());
                        Order orderToRemove = null;
                        foreach (Order order1 in orderList)
                        {
                            if(order1.OrderId == removeid)
                            {
                                orderToRemove = order1;
                                break;
                            }
                        }
                        if(orderToRemove != null)
                        {
                            orderList.Remove(orderToRemove);
                            Console.WriteLine("Removed order details successfully");
                        }
                        break;
                    case 5:
                        Console.WriteLine("\nShowing the total number of order");
                        Console.WriteLine(orderList.Count);
                        break;
                    case 6:
                        Console.WriteLine("\nsort order by amount");
                        orderList.Sort(new AmountComparer());
                        foreach(Order item in orderList)
                        {
                            Console.WriteLine($"OrderId:{item.OrderId},CustomerName:{item.CustomerName},Totalamount:{item.TotalAmount}");
                        }
                        break;
                    case 7:
                        Console.WriteLine("\nReverse the list to showing latest order");
                        orderList.Reverse();
                       foreach(Order item in orderList)
                        {
                            Console.WriteLine($"OrderId:{item.OrderId},CustomerName:{item.CustomerName},Totalamount:{item.TotalAmount}");

                        }
                       break;
                    case 8:
                        Console.WriteLine("\nfor exit");
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid Case number , please Enter between 1 to 7");
                        break;



                }
                Console.ReadLine();
            }
        }
        public class AmountComparer : IComparer
        {
            public int Compare(object x, object y)
            {
                return ((Order)x).TotalAmount.CompareTo(((Order)y).TotalAmount);
            }
        }
    }
}
