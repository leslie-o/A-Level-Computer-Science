using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLR7_Task_9
{
    internal class Program
    {

        //create record structure for a student
        public struct Student
        {
            public string Name;
            public int Age;
            public double Grade;
        }

        static void Main(string[] args)
        {//Task 9: INVESTIGATE   Adding User Input to a Record

            Student newStudent;  //creates empty record

            Console.Write("Enter student name: ");
            /*Use dot notation to modify student field*/ = Console.ReadLine();

            Console.Write("Enter student age: ");
            /*Use dot notation to modify student field*/ = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter student grade: ");
            /*Use dot notation to modify student field*/ = Convert.ToDouble(Console.ReadLine());
            
            // Display student details
            Console.WriteLine("\nStudent Details:");
            Console.WriteLine("Name: " + newStudent.Name);
            Console.WriteLine("Age: " + newStudent.Age);
            Console.WriteLine("Grade: " + newStudent.Grade);

        }
    }
}
