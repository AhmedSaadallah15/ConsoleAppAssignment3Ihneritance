using ConsoleAppAssignment3Ihneritance.Classes.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignment3Ihneritance.Classes
{
    public class AirConditioner : Appliance
    {

        private int _bTU;
        private int _fanSpeed;


        public int BTU 
        { 
            get => _bTU;


            set
            {
                if( value > 0)
                {
                    _bTU = value;
                }else
                {
                    Console.WriteLine("invalid BTU");
                }
            }
        }
        public int FanSpeed 
        {
            get => _fanSpeed;
            set
            {
                if(value >= 1 && value <= 5)
                {
                    _fanSpeed = value;
                }else
                {
                    Console.WriteLine("invalid fun speed");
                }
            }
        }
        public Mode Mode { get; set; } // type enum 


        public AirConditioner(string brand, string model, int powerUsage, int bTU, int fanSpeed, Mode mode)
            :base (brand , model , powerUsage)
        {
            BTU = bTU;
            FanSpeed = fanSpeed;
            Mode = mode;
        }


        public void CoolRoom()
        {
            if (Mode == Mode.Cool)
            {
                Console.WriteLine("Cool");
            }
            else
            {
                Console.WriteLine("is not cool");
            }
           
        }

        public void HeatRoom()
        {
            if (Mode == Mode.Heat)
            {
                Console.WriteLine("Heat");
            }else
            {
                Console.WriteLine("is not heat");
            }

        }


        public void ChangeFanSpeed(int speed)
        {
            if(speed >= 1 && speed <= 5)
            {
                Console.WriteLine("valid");
            }
            else
            {
                Console.WriteLine("invalid");
            }
        }

        




        ~AirConditioner()
        {
            Console.WriteLine("AirConditioner destroyed");
        }

    }
}
