using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student
{
    internal class Students
    {
        public string name;
        public int[] subjectMarks = new int[3];
        public void Calculateresult(out int total,out double avg,out char grade)
        {
            total = 0;
            for(int i = 0; i < subjectMarks.Length; i++)
            {
                total += subjectMarks[i];
            }
            avg = total / (double)subjectMarks.Length;
            if (avg >= 90)
                grade = 'A';
            else if (avg >= 75)
                grade = 'B';
            else if (avg >= 60)
                grade = 'C';
            else if (avg >= 50)
                grade = 'D';
            else
                grade = 'F';
              
        }
        public void DisplayResult(int total,double avg,char grade)
        {
            Console.WriteLine("Student Name : " + name);
            Console.WriteLine("subject 1 : " + subjectMarks[0]);
            Console.WriteLine("subject 2 : " + subjectMarks[1]);
            Console.WriteLine("student 3 : " + subjectMarks[2]);
            Console.WriteLine("Total Marks : " + total);
            Console.WriteLine("Average Marks : " + avg);
            Console.WriteLine("Grade     : " + grade);

            Console.WriteLine("                                      ");
        }
    }
}
