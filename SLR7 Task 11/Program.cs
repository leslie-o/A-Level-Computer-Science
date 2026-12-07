using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR7_Task_11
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
        {//Task 11: INVESTIGATE Manipulating Record Values in an Array
            //create an array of student records
            Student[] students = {
                new Student { Name = "Alice", Age = 17, Grade = "A" },
                new Student { Name = "Bob", Age = 18, Grade = "B" },
                new Student { Name = "Charlie", Age = 16, Grade = "C" }
            };

            //get name of student to upgrade
            Console.Write("Enter the name of the student to update: ");
            string nameToUpdate = Console.ReadLine();

            // Find and update student grade
            for (int i = 0; i < students.Length; i++)
            {
                if (students[i].Name == /*Type code here */)
                {
                    Console.Write("Enter new grade: ");
                    string newGrade = Console.ReadLine();
                    students[i]./*Type code here to update existing record*/;
                }
            }
            //display updated students list
            Console.WriteLine("Updated Student List:");
            for (int i = 0; i < students.Length; i++)
            {
                Console.WriteLine("Name: {0}, Age: {1}, Grade: {2}", students[i].Name, students[i].Age, students[i].Grade);
            }

        }
    }
}
