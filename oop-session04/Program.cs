using oop_session04.DeliverySystem.DeliveryCenterClasses;
using oop_session04.DeliverySystem.Interfaces;
using oop_session04.DeliverySystem.ShipmentClasses;

namespace oop_session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01 
            /*
             * Q1 Abstraction 
             * 
             * a) What is Abstraction in Object-Oriented Programming? 
             * 
             *     Abstraction is the process of hiding implementation details c
             *     
             * b) Why is abstraction considered one of the four pillars of OOP? 
             * 
             *     Abstraction hides complex implementation details and shows only the essential features
             *     of an object (through abstract classes and interfaces). This reduces complexity , allows
             *     implementations to change without affecting the code that uses them. It supports
             *     maintainability, reusability, and loose coupling .
             *      
             */

            #endregion

            #region Question02
            /*
             * Q2 Abstract Classes vs. Interfaces 
             * 
             * a) What is the difference between an Abstract Class and an Interface? 
             * 
             *     Abstract class -> can have fields and constructors – can use any access modifiers for members – 
             *      class can inherit one abstract class – provides base functionality and common behavior
             *      
             *     Interface -> cannot have fields and constructors – members inside are public by default -
             *       class can implement more than interface – define a contract
             *       
             * b) When would you choose an Interface instead of an Abstract Class? 
             * 
             *       when unrelated classes need to share a contract without sharing a common base 
             *       or implementation – class can inherit only one class but implement multiple interfaces
             *       
             * c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
             * 
             *     no , class inherits from only on abstract class – yes , class can implement multiple interfaces
             *     
             */

            #endregion

            #region Smart Delivery Management System  ( Abstraction · Abstract Classes · Interfaces · Interface Polymorphism )
            Console.WriteLine("=============================================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("=============================================================");

            DeliveryCenter center = new DeliveryCenter("Main Center");



            //  a. Create one StandardShipment. 
            //  b.Create one ExpressShipment.
            //  c.Create one InternationalShipment.

            DeliveryAddress addr = new DeliveryAddress("Cairo", "Tahrir Street", 15);

            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, addr);
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, addr, 30);
            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120, addr, "Germany", 100);

            //  d. Add all shipments to the DeliveryCenter. 
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);
            //  e. Print all shipment details.
            center.PrintAllShipments();
            Console.WriteLine("=============================================================");

            //  f. Print the tracking status of every shipment. 
            Console.WriteLine();
            Console.WriteLine("Tracking Status");
            Console.WriteLine();

            center.PrintTrackingStatuses();
            Console.WriteLine();


            Console.WriteLine("=============================================================");
            Console.WriteLine();
            Console.WriteLine("Insurance");
            Console.WriteLine();

            center.PrintInsuranceCost();

            //  h. Store the shipment objects in an ITrackable[] array and print their tracking statuses.


            Console.WriteLine("=============================================================");
            Console.WriteLine("Interface Polymorphism");
            Console.WriteLine("=============================================================");
            Console.WriteLine();
            ITrackable[] trackables = {standard , express, international};
            

            foreach(ITrackable t in trackables)
            {
                Console.WriteLine(t.GetTrackingStatus());
                Console.WriteLine();
            }

            // Store the shipment objects in an IInsurable[] array and print their insurance values.
            Console.WriteLine();
            Console.WriteLine();
            IInsurable[] insurables = {standard , express, international};

            foreach (IInsurable i in insurables)
            {
                string name = i.GetType().Name.Replace("Shipment", " Shipment");
                Console.WriteLine($"{name} Insurance : {i.CalculateInsurance():F2} EGP");
                Console.WriteLine();
            }
            Console.WriteLine("=============================================================");
            Console.WriteLine("\nInterface Polymorphism Demonstrated Successfully.");
            #endregion
        }
    }
}
