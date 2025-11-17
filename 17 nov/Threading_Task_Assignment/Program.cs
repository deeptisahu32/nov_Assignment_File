using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static System.Console;
using System.Threading.Tasks;

namespace Threading_Task_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var t1 = Task.Run(() =>
            {
                WriteLine("Print numbers 1-5\n");
                for (int i = 1; i <= 5; i++)
                    WriteLine(i);                  
            });
            var t2 = Task.Run(() =>
            {
                WriteLine("\nPrint numbers 1-6\n");
                for (int i = 6; i <= 10; i++)
                    WriteLine(i);
            });
            var t3 = Task.Run(() =>
            {
                WriteLine("All numbers Printed");
            });
            Task.WaitAll(t1,t2,t3);
            WriteLine("Done");
        }
    }
}
