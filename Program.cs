using System.Reflection.Metadata;
using System.Timers;

namespace OOP_Assignment_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part 1

            #region Q1

            // a) What happens when you assign one object variable to another object variable?

            //Both variables refer to the same object in memory.


            //b) Does assigning one object to another create a new object? Explain.

            //No, it only copies the reference, not the actual object.


            //c) What is the difference between copying an object and copying its reference?

            //Copying an object creates a new independent object, while copying a reference makes two variables refer to the same object.

            #endregion

            #region Q2

            //a) What is a Shallow Copy?

            //A Shallow Copy creates a new object but copies references of reference - type members.


            //b) What is a Deep Copy?

            //A Deep Copy creates a new object and independent copies of its reference-type members.


            //c) What happens to reference-type members when a Shallow Copy is created?

            //They share the same referenced objects.


            //d) What happens to reference-type members when a Deep Copy is created?

            //They refer to separate copied objects.


            //e) Give one situation where Deep Copy would be safer than Shallow Copy.

            //When modifying a copied shipment's address should not affect the original shipment.


            #endregion

            #region Q3

            //a) What is a static field, and how is it different from an instance field ?
            //A static field belongs to the class and is shared between all objects, while an instance field belongs to each individual object.

            //b) What is a static method? Can a static method directly access instance members?
            //A static method belongs to the class. No, it cannot directly access instance members without an object.

            //c) What is a static constructor, and when is it executed?
            //A static constructor initializes static members.It executes automatically once before the class is used for the first time.

            //d) What is a static class? Can you create an object from a static class?
            //A static class contains only static members.No, you cannot create an object from a static class.


            #endregion

            #region Q4

            // a) What is an Extension Method?
            //An Extension Method allows adding new methods to an existing type without modifying its original source code.

            //b) What keyword must be used in the first parameter of an extension method ?
            //this

            //c) Where must an extension method be declared?
            //Inside a static class.

            //d) Can an extension method access private members of the class it extends?
            //No, it cannot directly access private members.


            #endregion

            #endregion

            #region part 2



                DeliveryUtilities.PrintSystemTitle();

                Smart_Delivery.Shipment.GetTotalShipmentsCreated();

                DeliveryUtilities.PrintSeparator();
                Console.WriteLine("Creating Shipments...");
                DeliveryUtilities.PrintSeparator();

                Smart_Delivery.DeliveryAddress address1 = new Smart_Delivery.DeliveryAddress("Cairo", "Nasr Street", 10);
                Smart_Delivery.DeliveryAddress address2 = new Smart_Delivery.DeliveryAddress("Cairo", "Tahrir Street", 20);
                Smart_Delivery.DeliveryAddress address3 = new Smart_Delivery.DeliveryAddress("Cairo", "Main Street", 30);

                Smart_Delivery.StandardShipment standard = new Smart_Delivery.StandardShipment("SH001", "Laptop", 3m, 70m, address1);
                Smart_Delivery.ExpressShipment express = new Smart_Delivery.ExpressShipment("SH002", "Mobile Phone", 2m, 50m, address2, 30m);
                Smart_Delivery.InternationalShipment international = new Smart_Delivery.InternationalShipment("SH003", "Documents", 8m, 50m, address3, "Germany", 160m);

                Console.WriteLine("Standard Shipment Created");
                Console.WriteLine("Express Shipment Created");
                Console.WriteLine("International Shipment Created");

                Console.WriteLine("Total Shipments Created : " + Smart_Delivery.Shipment.GetTotalShipmentsCreated());

                // Q1: Object Copying

                DeliveryUtilities.PrintSeparator();
                Console.WriteLine("Object Copying");
                DeliveryUtilities.PrintSeparator();

                Smart_Delivery.Shipment shipment1 = standard;
                Smart_Delivery.Shipment shipment2 = shipment1;

                Console.WriteLine("Original Shipment : " + shipment1.TrackingCode);
                Console.WriteLine("Assigned Shipment : " + shipment2.TrackingCode);
                Console.WriteLine("Same Object : " + ReferenceEquals(shipment1, shipment2));

                Smart_Delivery.Shipment actualCopy = shipment1.CopyShipment();

                Console.WriteLine("Actual Copy Is Same Object : " + ReferenceEquals(shipment1, actualCopy));

                // Q2: Shallow Copy

                DeliveryUtilities.PrintSeparator();
                Console.WriteLine("Shallow Copy");
                DeliveryUtilities.PrintSeparator();

                Smart_Delivery.Shipment shallowCopy = standard.ShallowCopy();

                Console.WriteLine("Original Shipment Address : " + standard.Destination.City);
                Console.WriteLine("Copied Shipment Address : " + shallowCopy.Destination.City);

                Console.WriteLine("Changing copied shipment address...");

                shallowCopy.Destination.City = "Giza";

                Console.WriteLine("Original Shipment Address : " + standard.Destination.City);
                Console.WriteLine("Copied Shipment Address : " + shallowCopy.Destination.City);
                Console.WriteLine("Same DeliveryAddress Object : " + ReferenceEquals(standard.Destination, shallowCopy.Destination));

                standard.Destination.City = "Cairo";

                // Q3: Deep Copy

                DeliveryUtilities.PrintSeparator();
                Console.WriteLine("Deep Copy");
                DeliveryUtilities.PrintSeparator();

                Smart_Delivery.Shipment deepCopy = standard.DeepCopy();

                Console.WriteLine("Original Shipment Address : " + standard.Destination.City);
                Console.WriteLine("Copied Shipment Address : " + deepCopy.Destination.City);

                Console.WriteLine("Changing copied shipment address...");

                deepCopy.Destination.City = "Giza";

                Console.WriteLine("Original Shipment Address : " + standard.Destination.City);
                Console.WriteLine("Copied Shipment Address : " + deepCopy.Destination.City);
                Console.WriteLine("Same DeliveryAddress Object : " + ReferenceEquals(standard.Destination, deepCopy.Destination));

                // Q4: Static Field

                Console.WriteLine("Total Shipments Created : " + Smart_Delivery.Shipment.TotalShipmentsCreated);

                // Q5: Static Constructor

                // Q6: Static Method

                Console.WriteLine("Total Shipments Created : " + Smart_Delivery.Shipment.GetTotalShipmentsCreated());

                // Q7: Static Class

                DeliveryUtilities.PrintSeparator();
                Console.WriteLine("Static Utilities");
                DeliveryUtilities.PrintSeparator();

                DeliveryUtilities.PrintSystemTitle();

                // Q8: Extension Methods

                DeliveryUtilities.PrintSeparator();
                Console.WriteLine("Extension Methods");
                DeliveryUtilities.PrintSeparator();

                Console.WriteLine(standard.GetSummary());
                Console.WriteLine(express.GetSummary());
                Console.WriteLine(international.GetSummary());

                Console.WriteLine("SH001 Is Delivered : " + standard.IsDelivered());
                Console.WriteLine("SH003 Is Delivered : " + international.IsDelivered());

                // Q9: Partial Shipment Class

                DeliveryUtilities.PrintSeparator();
                Console.WriteLine("Tracking Status");
                DeliveryUtilities.PrintSeparator();

                Console.WriteLine(standard.GetTrackingStatus());

                // Q10: Partial Method

                standard.UpdateTrackingStatus("Out For Delivery");

                Smart_Delivery.Driver driver = new Smart_Delivery.Driver(1, "Ahmed Mohamed", "01000000000");

                Smart_Delivery.DeliveryCenter center = new Smart_Delivery.DeliveryCenter();

                center.CenterName = "Main Delivery Center";
                center.Driver = driver;

                center.AddShipment(standard);
                center.AddShipment(express);
                center.AddShipment(international);

                center.PrintAllShipments();

                Console.WriteLine("\n========== Tracking Statuses ==========");

                center.PrintTrackingStatuses();

                Console.WriteLine("\n========== Insurance Costs ==========");

                Smart_Delivery.DeliveryReport.PrintInsurance(standard);
                Smart_Delivery.DeliveryReport.PrintInsurance(express);
                Smart_Delivery.DeliveryReport.PrintInsurance(international);

                Smart_Delivery.ITrackable[] trackableShipments =
                {
                standard,
                express,
                international
            };

                Console.WriteLine("\n========== ITrackable Array ==========");

                foreach (Smart_Delivery.ITrackable shipment in trackableShipments)
                {
                    Smart_Delivery.DeliveryReport.PrintShipment(shipment);
                }

                Smart_Delivery.IInsurable[] insurableShipments =
                {
                standard,
                express,
                international
            };

                Console.WriteLine("\n========== IInsurable Array ==========");

                foreach (Smart_Delivery.IInsurable shipment in insurableShipments)
                {
                    Smart_Delivery.DeliveryReport.PrintInsurance(shipment);
                }

                DeliveryUtilities.PrintSeparator();
                Console.WriteLine("Partial Method");
                DeliveryUtilities.PrintSeparator();

                express.UpdateTrackingStatus("Delivered");

                DeliveryUtilities.PrintSeparator();
                Console.WriteLine("Assignment Completed");
                DeliveryUtilities.PrintSeparator();

                Console.ReadKey();
            }
        }
    }


            #endregion
