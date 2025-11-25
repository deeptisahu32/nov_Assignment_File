using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Assignment
{
   public class Student_TestCaseSource
   {
        public static object[] myvalues =
        {
            new object[] {41 },
            new object[] {42 },
            new object[] {44 },
            new object[] {45 },
            new object[] {56 },
            new object[] {67 },
            new object[] {78 }
        };

        [Test]
        [TestCaseSource(nameof(myvalues))]
        public void Test1(int marks)
        {
            bool isPass = marks > 40;
            Assert.AreEqual(true, isPass);
        }
   }
}
