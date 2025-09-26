using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignment3Ihneritance.Classes
{
    public class Person
    {

        private string _name;
        private int _age;


        public string Name
        {
            get => _name;

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _name = value;
                }
                else
                {
                    Console.WriteLine("invalid name");
                }

            }





        }

        public int Age
        {
            get => _age;
            set
            {
                if (value > 0)
                {
                    _age = value;
                }
                else
                {
                    Console.WriteLine("invalid age");
                }
            }





        }


        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

     
        public virtual void ShowDetails()
        {
            Console.WriteLine($"Person name is {Name} and his age is {Age}");
        }






        ~Person()
        {
            Console.WriteLine($"Person {Name} destroyed");        
            
        }
    }
}
