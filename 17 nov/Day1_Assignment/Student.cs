using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Assignment
{
    internal partial class Student
    {
        public string Name { get; set; } = "Raj";
        public int Age { get; set; } = 21;
    }


    static class OwnMethod1
    {
        public static bool IsUpper(this string str)
        {
            return str == str.ToUpper();
        }
    }

    static class OwnMethod2
    {
        public static int SumOfSquare(this IEnumerable<int> number)
        {
            return number.Sum(n => n * n);
        }
    }

    
}
