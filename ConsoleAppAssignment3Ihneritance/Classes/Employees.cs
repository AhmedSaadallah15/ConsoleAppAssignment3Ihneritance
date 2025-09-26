using ConsoleAppAssignment3Ihneritance.Classes.enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ConsoleAppAssignment3Ihneritance.Classes
{
    internal class Employees
    {


        private string? _name;  // validation on name to be not null or white sapce 
        private decimal _salary;// validation on salary to be > 0 and not negative

        public int Id { get; set; }
        public string Name {



            get => _name;
                
                
           set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _name = value;
                }

            }
        
        
        }
        public SecurityPrivileges SecurityLevel { get; set; }

        public decimal Salary {

            get => _salary;



            set
            {
                if (value > 0)
                {
                    _salary = value;
                    
                }else
                {
                    Console.WriteLine("invalid salary");
                }


               
            }
            
            
        
        
        
        }

        public HiringDate HireDate { get; set; } // class hiredate 

        public Gender Gender { get; set; }

        public Employees(int id, string name, SecurityPrivileges securityLevel,
            decimal salary, HiringDate hireDate, Gender gender)
        {
            Id = id;
            Name = name;
            SecurityLevel = securityLevel;
            Salary = salary;
            HireDate = hireDate;
            Gender = gender;
        }



     


        public override string ToString()
        {
            return $"Id = {Id} and Name = {Name} and " +
                $"Security Level  is {SecurityLevel} and " +
                $"hire date is {HireDate} and " +
                $"gender is {Gender} " +
                $"and salary is {Salary:C}";


        }



         




    }
}
