using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignment3Ihneritance.Classes
{
    public class WashingMachine : Appliance
    {

        private int _capacity;
        private int _spinSpeed;

        public int Capacity 
        { 
            get => _capacity;
            set
            {
                if (value > 0)
                {
                    _capacity = value;
                }else
                {
                    Console.WriteLine("invalid capacity");
                }
            } 
        
        
        }
        public int SpinSpeed
        {
            get => _spinSpeed;
            set
            {
                if (value > 0)
                {

                    _spinSpeed = value;
                }else
                {
                    Console.WriteLine("invalid sprint speed");
                }
            }
        }
        public bool HasDryer { get; set; }


        public WashingMachine(string brand, string model, int powerUsage ,int capacity, int spinSpeed, bool hasDryer) 
            : base (brand , model , powerUsage) 
        {
            Capacity = capacity;
            SpinSpeed = spinSpeed;
            HasDryer = hasDryer;
        }


        public void StartWash()
        {
            Console.WriteLine( $"Started washing with capacity {Capacity} kg");
        }

        public void Rinse()
        {
            Console.WriteLine("Rinsing clothes");
        }



        public void Spin()
        {
            if(SpinSpeed > 0)
            {
                Console.WriteLine($"Spinning at {SpinSpeed} rpm");
            }else
            {
                Console.WriteLine("invalid sprint speed");
            }
        }



        ~WashingMachine () 
        {

            Console.WriteLine("WashingMachine destroyed");
        }


    }
}
