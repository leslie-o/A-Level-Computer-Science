using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR7_Task_10
{
    internal class Program
    {
        //create record structure for a student
        public struct Student
        {
            public string Name;
            public int Age;
            public string Grade;
        }
        static void Main(string[] args)
        {//Task 10: INVESTIGATE Using an Array to Store Multiple Records

            Student[] students = new Student[3];

            students[0] = new Student { Name = "Alice", Age = 17, Grade = "A" };
            students[1] = new Student { Name = "Bob", Age = 18, Grade = "B" }; 
            // Add a third student here

            Console.WriteLine("Student List:");
            for (int i = 0; i < students.Length; i++)
            {
                Console.WriteLine("Name: {0}, Age: {1}, Grade: {2}", students[i].Name, students[i].Age, students[i].Grade);
            }

        }
    }
}
