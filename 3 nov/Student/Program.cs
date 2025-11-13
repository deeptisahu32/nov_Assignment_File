using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter number of students: ");
            int count = Convert.ToInt32(Console.ReadLine());
            Students[] students = new Students[count];
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\n-- Enter details for student {i + 1}--");
                students[i] = new Students();
                Console.Write("Enter student name :");
                students[i].name = Console.ReadLine();
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"Enter Marks for Subject {j + 1}: ");
                    students[i].subjectMarks[j] = Convert.ToInt32(Console.ReadLine());

                }

            }
            Console.WriteLine("\n======== Student Report =========");
             foreach (var stu in students)
            {
                stu.Calculateresult(out int total, out double avg, out char grade);
                stu.DisplayResult(total, avg, grade);
            }
            Console.ReadLine();

        }
    }
}
