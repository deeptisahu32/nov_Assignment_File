using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Student
{

    public class Students
    {
        public string Name { get; set; }
        public string Class { get; set; }
        public int TotalMarks { get; set; }
        public char Gender { get; set; }

        // Override ToString using Expression-bodied member
        public override string ToString() => $"{Name}, Class: {Class}, Total Marks: {TotalMarks}";
    }


    internal class Program
    {


        // Dictionary to store student details
        private static Dictionary<int, Students> students = new Dictionary<int, Students>
        {
          { 1, new Students { Name = "Rahul", Class = "10A", TotalMarks = 450, Gender = 'M' } },
          { 2, new Students{ Name = "Priya", Class = "10B", TotalMarks = 320, Gender = 'F' } },
          { 3, new Students { Name = "Amit", Class = "10C", TotalMarks = 280, Gender = 'M' } }
        };


        // Method to show all students
        public static async void ShowAllStudents()
        {
            try
            {
                foreach (var student in students.Values)
                {
                    Console.WriteLine(student.ToString());
                }
            }
            catch (Exception ex) when (ex.Message.Contains("Less than 300"))
            {
                await Task.CompletedTask; // Using await keyword in catch block
            }
        }


        // Async method to get student by ID
        public static async Task<Students> GetStudentAsync(int id = 0)
        {

            try
            {
                Students student;
                if (id == 0 || !students.ContainsKey(id))
                {
                    student = new Students { Name = "Default", Class = "NA", TotalMarks = 0, Gender = 'N' };
                }
                else
                {
                    student = students[id];
                    if (student.TotalMarks < 300)
                    {
                        throw new Exception("Less than 300");
                    }
                }
                return await Task.FromResult(student);
            }

            catch (Exception ex) when (ex.Message.Contains("Less than 300"))
            {
                await Task.CompletedTask; // Using await keyword in catch block
                Console.WriteLine("Exception: " + ex.Message);
                return new Students { Name = "Error", Class = "NA", TotalMarks = 0, Gender = 'N' };
            }


        }




        public  static async Task Main(string[] args)
        {
            ShowAllStudents();

            var student = await GetStudentAsync(3);
            Console.WriteLine(student.ToString());
        }

    }
}
