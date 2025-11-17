using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student studnet = new Student();
            studnet.DisplayDetails();

            // for checking uppercase

            string Text = "DEEPTI";
            Console.WriteLine($"Is this Text in upper case : {Text.IsUpper()}");
            

            // for Sum of square

            List<int>nums=new List<int> { 2, 3, 4 };
            Console.WriteLine($"Sum Of Square numbers : {nums.SumOfSquare()}");
        }
    }
}
