using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace Threading_Task_Assignment
{
    internal class Assignment2
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            Task<int> t1 = Task.Run(() => random.Next(1,100));
            Task<int> t2 = Task.Run(() => random.Next(1, 100));
            Task<int> t3 = Task.Run (() => random.Next(1, 100));

            Task.WhenAll(t1, t2, t3).ContinueWith(t =>
            {
                WriteLine("random 3  numbers\n");
                foreach (var num in t.Result)
                    WriteLine(num);
                WriteLine($"Sum of Numbers => {t.Result.Sum()}");
            }).Wait();
        }
    }
}
