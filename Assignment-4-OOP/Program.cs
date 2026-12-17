using System.Diagnostics.Contracts;

namespace Assignment_4_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Part_01
            //Q1
            //Q1 Abstraction
            //a)  What is Abstraction in Object - Oriented Programming ?
            //b)  Why is abstraction considered one of the four pillars of OOP? 
            //--------------------------ans------------------------------------
            //a)Abstraction is one of the main concepts in oop means hiding unnecessary implementation details and showing only the essential features of an object

            //b)Abstraction is considered one of the four pillars of oop because it
            //1)reduces code complexity
            //2)hides unnecessary implementation details
            //3)makes code easier to understand and maintain
            //4)provides a common structure for different classes

            //Encapsulation->Inheritance->Polymorphism->Abstraction
            //-------------------------------------------------------------------

            //Q2  Abstract Classes vs. Interfaces 
            //a)  What is the difference between an Abstract Class and an Interface?
            //b)  When would you choose an Interface instead of an Abstract Class?
            //c)  Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            //-----------------------ans--------------------------------------------
            //a)
            //- Abstract Class Can contain fields constructors and implemented or abstract methods
            //-Interface Defines a contract that classes must implement

            //b)When different classes need to share common behavior without sharing the same parent class

            //c)
            //Abstract Classes No a class can inherit from only one class
            // Interfaces Yes a class can implement multiple interfaces
            #endregion


            #region part_02
            
                DeliveryAddress address1 =
                    new DeliveryAddress("Cairo", "Nasr City", 10);

                DeliveryAddress address2 =
                    new DeliveryAddress("Giza", "October", 20);

                DeliveryAddress address3 =
                    new DeliveryAddress("Alexandria", "Miami", 30);


                StandardShipment standard = new StandardShipment(
                    "SH001",
                    "Books",
                    2m,
                    50m,
                    address1
                );


                ExpressShipment express = new ExpressShipment(
                    "SH002",
                    "Laptop",
                    3m,
                    60m,
                    address2,
                    25m
                );


                InternationalShipment international =
                    new InternationalShipment(
                        "SH003",
                        "Mobile",
                        4m,
                        70m,
                        address3,
                        "Germany",
                        30m
                    );


                DeliveryCenter center =
                    new DeliveryCenter("Main Delivery Center");


                center.AddShipment(standard);
                center.AddShipment(express);
                center.AddShipment(international);


                Console.WriteLine("ALL SHIPMENT DETAILS");

                center.PrintAllShipments();


                center.PrintTrackingStatuses();


                center.PrintAllInsuranceCosts();


                Console.WriteLine(" ITRACKABLE ARRAY ");

                ITrackable[] trackableShipments =
                {
                standard,
                express,
                international
            };

                foreach (ITrackable shipment in trackableShipments)
                {
                    Console.WriteLine(shipment.GetTrackingStatus());
                }


                Console.WriteLine(" IINSURABLE ARRAY ");

                IInsurable[] insurableShipments =
                {
                standard,
                express,
                international
            };

                foreach (IInsurable shipment in insurableShipments)
                {
                    Console.WriteLine(
                        "Insurance Cost: " + shipment.CalculateInsurance()
                    );
                }


                Console.WriteLine("\nProgram Finished.");

                Console.ReadKey();


            #endregion









        }
    }

  }






          


































