using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignment3Ihneritance.Classes
{
    public class Refrigerator : Appliance
    {

        private int _volume;


        public int Volume
        {
            get => _volume;

            set
            {
                if (value > 0)
                {
                    _volume = value;
                }
                else
                {
                    Console.WriteLine("invalid volume");
                }
            }
        }
        public bool HasFreezer { get; set; }
        public int Temperature { get; set; }


        public Refrigerator(string brand , string model , int powerUsage ,
            int volume, bool hasFreezer, int temperature)
            :base ( brand , model ,  powerUsage)
        {
            Volume = volume;
            HasFreezer = hasFreezer;
            Temperature = temperature;
        }


        public void cool()
        {
            if (Temperature <= 10)
            {
                Console.WriteLine($"the Temperature is {Temperature} c");
            }else
            {
                Console.WriteLine("invalid Temperature");
            }
        }

        public void Defrost()
        {
            Console.WriteLine("Defrosting...");
        }


        public void SetTemperature(int temp)
        {
            if (temp >= -5 && temp <= 10)
            {
                Temperature = temp;
                Console.WriteLine($"the Temperature = {Temperature} c ");
            }
            else
            {
                Console.WriteLine("invalid Temperature");
            }
        }

        ~Refrigerator()
        {
            Console.WriteLine("Refrigerator destroyed");
        }


    }
}
