using ConsoleAppAssignment3Ihneritance.Classes;
using ConsoleAppAssignment3Ihneritance.Classes.enums;

namespace ConsoleAppAssignment3Ihneritance;

internal class Program
{


   


    static void Main(string[] args)
    {
        #region Num1&2&3
        static void Employee()
        {

            Employees[] EmpArr =
            [
                new Employees(1, "Ahmed", SecurityPrivileges.Developer,
                    1000, new HiringDate(20, 10, 2021), Gender.Male),
                new Employees(2, "Sarah", SecurityPrivileges.guest,
                    1200, new HiringDate(10, 05, 2020), Gender.Female),
                new Employees(3, "Ali", SecurityPrivileges.DBA,
                  2000, new HiringDate(15, 06, 2023), Gender.Male),
            ];


            foreach (Employees emp in EmpArr)
            {

                Console.WriteLine(emp);
            
            }



            //Console.WriteLine(emp1);
            //Console.WriteLine(emp2);



        }




        //Employee();

        #endregion

        #region Num4

        static void ApplianceClasses()
        {

            WashingMachine wash = new WashingMachine("toshiba" ,"new" , 200,100,50,true );

            Refrigerator Refrigerator = new Refrigerator ("samsung" , "old" , 250 , 100,false , 10);

            Microwave Microwave = new Microwave("apple","new" , 150 , 500 , true , 120);

            AirConditioner AirConditioner = new AirConditioner("samsung" , "new" , 200 , 1200,2 , Mode.Cool);


            wash.TurnOff();
            wash.TurnOn();
            wash.ShowInfo();

            wash.StartWash();
            wash.Rinse();
            wash.Spin();

            Refrigerator.cool();
            Refrigerator.Defrost();


        }




        // ApplianceClasses();

        #endregion


        #region Num5

        static void PersonStudent()
        {
            GraduateStudent student1 = new GraduateStudent("Ahmed" , 25 , 1,"math" , "anything","mohamed");

            student1.ShowDetails();
            student1.Study();
            student1.DefendThesis();


            //when remove from GC will show the massage or we can force it 

            //student1 = null; 
            //GC.Collect();
            //GC.WaitForPendingFinalizers();

        }


        // PersonStudent();

        #endregion


        #region Num6

        // class diagram 


        #endregion



    }


}
