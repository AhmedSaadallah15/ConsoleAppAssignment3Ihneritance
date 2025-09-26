using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignment3Ihneritance.Classes
{
    public class Microwave : Appliance
    {

        public int Wattage { get; set; }
        public bool HasGrill { get; set; }
        public int Timer { get; set; }


        public Microwave(string brand, string model, int powerUsage, int wattage, bool hasGrill, int timer)
            :base (brand , model , powerUsage)
        {
            Wattage = wattage;
            HasGrill = hasGrill;
            Timer = timer;
        }


        public void Heat()
        {
            if (Timer > 0)
            {
                Console.WriteLine($"Heating for {Timer} minutes at {Wattage} watts");
            }else
            {
                Console.WriteLine("invalid time");
            }
            
        }


        public void Grill()
        {
            if (HasGrill)
            {
                Console.WriteLine("Grilling food");
            }else
            {
                Console.WriteLine("No grill available");
            }
        }

        public void Stop()
        {
            Console.WriteLine("Microwave stopped");
        }

        ~Microwave()
        {
            Console.WriteLine("Microwave destroyed");
        }
    }
}
