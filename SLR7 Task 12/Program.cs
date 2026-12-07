using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SLR7_Task_12.Program;

namespace SLR7_Task_12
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
        {//Task 12: INVESTIGATE Storing Multiple Records in a List

            List<Student> studentList = new List<Student>();

            // Add students to the list
            studentList.Add(new Student { Name = "Alice", Age = 17, Grade = "A" });
            studentList.Add(new Student { Name = "Bob", Age = 18, Grade = "B" });
            // Add another student here

            Console.WriteLine("Student List:");
            for (int i = 0; i < studentList.Count; i++)
            {
                Console.WriteLine("Name: {0}, Age: {1}, Grade: {2}", studentList[i].Name, studentList[i].Age, studentList[i].Grade);
            }
        }
    }
}
