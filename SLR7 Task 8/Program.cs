using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SLR7_Task_8
{
    internal class Program
    {
        //Complete the Student record with properties for Name, Age, and Grade.
        public struct Student
        {
            // Complete the record properties here
        }
        static void Main(string[] args)
        {//Task 8: INVESTIGATE   Creating a Record

            //TODO: Modify the student record creation to include initial values for Name, Age, and Grade.

            Student student = new Student { /*Modify to include initial values*/};

            // Display student details
            Console.WriteLine("Student Name: " + student.Name);
            Console.WriteLine("Student Age: " + student.Age);
            Console.WriteLine("Student Grade: " + student.Grade);
        }
    }
}
