using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignment3Ihneritance.Classes
{
    public class Appliance
    {

        private string _brand;
        private string _model;
        private int _powerUsage;


        public string Brand {

            get => _brand;

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _brand = value;
                }else
                {
                    Console.WriteLine("invalid barnd name");
                }
            } 

        }
            
        public string Model {

            get => _model;

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _model = value;
                }
                else
                {
                    Console.WriteLine("invalid model name");
                }
            }
        
        }
        public int PowerUsage
        {

            get => _powerUsage;


            set
            {
                if(value > 0)
                {
                    _powerUsage = value;
                }else
                {
                    Console.WriteLine("invalid number");
                }
            }
        }



        public Appliance(string brand, string model, int powerUsage)
        {
            Brand = brand;
            Model = model;
            PowerUsage = powerUsage;
        }


        public void TurnOn()
        {
            Console.WriteLine($"Appliance {Brand} {Model} is now ON");
        }
        public void TurnOff()
        {
            Console.WriteLine($"Appliance {Brand} {Model} is now OFF");
        }

        public void ShowInfo()
        {
            Console.WriteLine($"brand = {Brand} and model = {Model} and PowerUsage = {PowerUsage}"); 
                
        }

        // its not recomended 
        // should be alert when the GC remove it from the heap 
        ~Appliance()
        {
            Console.WriteLine($"Appliance [{Brand} {Model}] destroyed");
        }

    }
}
