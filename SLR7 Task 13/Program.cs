using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR7_Task_13
{
    //create record structure for a student
    public struct Student
    {
        public string Name;
        public int Age;
        public string Grade;
    }
    internal class Program
    {
        static void Main(string[] args)
        {//Task 13: INVESTIGATE Creating and Modifying a Populated List 

            // Initialize a populated list of students
            List<Student> studentList = new List<Student>
            {
                new Student { Name = "Alice", Age = 17, Grade = "A" },
                new Student { Name = "Bob", Age = 18, Grade = "B" },
                new Student { Name = "Charlie", Age = 16, Grade = "C" }
            };

            //display all student details
            Console.WriteLine("Initial Student List:");
            foreach (Student student in studentList)
            {
                Console.WriteLine("Name: {0}, Age: {1}, Grade: {2}", student.Name, student.Age, student.Grade);
            }

            // TODO: Insert a new student named "Daisy", aged 17, with a grade A at index 1
            studentList.Insert(1, new Student {/*Type code create record for Daisy here*/});

            // TODO: Check if "Alice" exists in the list, then remove her
            for (int i = 0; i < studentList.Count; i++)
            {
                if (/*Type condition here*/)
                {
                    /*Type code to remove record at found index here*/;
                }
            }

            //loop through list and output record values
            Console.WriteLine("\nAfter Changes:");
            foreach (Student student in studentList)
            {
                Console.WriteLine("Name: {0}, Age: {1}, Grade: {2}", student.Name, student.Age, student.Grade);
            }
        }
    }
}
