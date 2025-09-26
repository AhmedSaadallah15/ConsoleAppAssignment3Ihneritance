using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignment3Ihneritance.Classes
{
    public class GraduateStudent : Student
    {

        private string _thesisTitle;
        private string _advisorName;


        public string ThesisTitle 
        {
            get => _thesisTitle;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _thesisTitle = value;
                }else
                {
                    Console.WriteLine("invalid Thesis Title");
                }
            }
        }

        public string AdvisorName 
        {
            get => _advisorName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _advisorName = value;
                }
                else
                {
                    Console.WriteLine("invalid Advisor Name");
                }
            }
        }


        public GraduateStudent(string name, int age, int studentID, string major, string thesisTitle, string advisorName)
            : base (name , age , studentID , major)
        {
            ThesisTitle = thesisTitle;
            AdvisorName = advisorName;
        }



        public void DefendThesis()
        {
            Console.WriteLine($"Graduate student {Name} defends thesis {ThesisTitle}, supervised by {AdvisorName}");
        }



        public override void ShowDetails()
        {
            base.ShowDetails();
            Console.WriteLine($"defends thesis {ThesisTitle}, supervised by {AdvisorName}");
        }





        ~GraduateStudent()
        {
            Console.WriteLine($"GraduateStudent {Name} destroyed");
        }


    }
}
