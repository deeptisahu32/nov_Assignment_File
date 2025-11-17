using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Threading_Task_Assignment
{
    internal class Assignment3
    {
        static void Main(string[] args)
        {

            int number = 5;

            Task<int> factorialTask = Task.Run(() =>
            {
                int result = 1;
                for (int i = 1; i <= number; i++)
                    result *= i;
                return result;
            });

            Console.WriteLine($"Factorial of {number} is {factorialTask.Result}");

        }
    }
}
