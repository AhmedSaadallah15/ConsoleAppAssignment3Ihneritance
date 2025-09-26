using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignment3Ihneritance.Classes
{
    public class Student : Person
    {

        public int StudentID { get; set; }

        public string Major { get; set; }


        public Student(string name, int age, int studentID, string major) : base (name, age)
        {
            StudentID = studentID;
            Major = major;
        }



        public void Study()
        {
            Console.WriteLine($"Student {Name} is studying {Major}");
        }


        //Override ShowDetails()
        public  override void ShowDetails()
        {
            Console.WriteLine($"student name = {Name} and his age = {Age} and his id = {StudentID} and major = {Major}") ;
        }


        ~Student()
        {
            Console.WriteLine($"Student {Name} destroyed");

        }


    }
}
