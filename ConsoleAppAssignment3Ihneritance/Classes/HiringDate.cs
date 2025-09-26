using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignment3Ihneritance.Classes
{
    internal class HiringDate
    {

        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }


        public HiringDate(int day, int month, int year)
        {

            if (day <= 1 || day <= 31)
            {
                Day = day;
            }else
            {
                Console.WriteLine("this is not a day");
            };


            if (month <= 1 || month <= 12) 
            {
                Month = month;

            }else
            {
                Console.WriteLine("this is not a month");
            };

            if(year <= 1995 || year <= 2025)
            {
                Year = year;
            }
            else
            {
                Console.WriteLine("invalid year");
            }

                
        }


        public override string ToString()
        {
            return $"day = {Day} and the month = {Month} and year = {Year}";
        }




    }
}
