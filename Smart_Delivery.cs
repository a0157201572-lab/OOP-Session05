using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Assignment_5
{

    public partial class Smart_Delivery
    {
        // Question 1: Object Copying - DeliveryAddress Class

        public class DeliveryAddress
        {
            public string City;
            public string Street;
            public int BuildingNumber;

            public DeliveryAddress(string city, string street, int buildingNumber)
            {
                City = city;
                Street = street;
                BuildingNumber = buildingNumber;
            }

            public string GetFullAddress()
            {
                return BuildingNumber + " " + Street + ", " + City;
            }
        }

        // Question 3: Update StandardShipment

        public class StandardShipment : Shipment, IInsurable
        {
            public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                TrackingStatus = "In Transit";
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5); }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("\nStandard Shipment");
                Console.WriteLine("Tracking Code: " + TrackingCode);
                Console.WriteLine("Description: " + Description);
                Console.WriteLine("Weight: " + Weight + " KG");
                Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
                Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
            }

            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.05m;
            }
        }

        // Question 3: Update ExpressShipment

        public class ExpressShipment : Shipment, IInsurable
        {
            private decimal extraFee;

            public decimal ExtraFee
            {
                get { return extraFee; }
                set
                {
                    if (value >= 0)
                        extraFee = value;
                }
            }

            public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                ExtraFee = extraFee;
                TrackingStatus = "Out For Delivery";
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + ExtraFee; }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("\nExpress Shipment");
                Console.WriteLine("Tracking Code: " + TrackingCode);
                Console.WriteLine("Description: " + Description);
                Console.WriteLine("Weight: " + Weight + " KG");
                Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
                Console.WriteLine("Extra Fee: " + ExtraFee + " EGP");
                Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
            }

            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.08m;
            }
        }

        // Question 3: Update InternationalShipment

        public class InternationalShipment : Shipment, IInsurable
        {
            private string destinationCountry;
            private decimal customsFee;

            public string DestinationCountry
            {
                get { return destinationCountry; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        destinationCountry = value;
                }
            }

            public decimal CustomsFee
            {
                get { return customsFee; }
                set
                {
                    if (value >= 0)
                        customsFee = value;
                }
            }

            public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                DestinationCountry = destinationCountry;
                CustomsFee = customsFee;
                TrackingStatus = "Delivered";
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + CustomsFee; }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("\nInternational Shipment");
                Console.WriteLine("Tracking Code: " + TrackingCode);
                Console.WriteLine("Description: " + Description);
                Console.WriteLine("Weight: " + Weight + " KG");
                Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
                Console.WriteLine("Destination Country: " + DestinationCountry);
                Console.WriteLine("Customs Fee: " + CustomsFee + " EGP");
                Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
            }

            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.12m;
            }

            public virtual void GenerateCustomsReport()
            {
                Console.WriteLine("Customs Report Generated Successfully.");
            }
        }

        // Question 4: Create ITrackable

        public interface ITrackable
        {
            string GetTrackingStatus();
        }

        // Question 5: Create IInsurable

        public interface IInsurable
        {
            decimal CalculateInsurance();
        }

        // Assignment 04: DeliveryReport

        public static class DeliveryReport
        {
            public static void PrintShipment(ITrackable shipment)
            {
                if (shipment != null)
                    Console.WriteLine(shipment.GetTrackingStatus());
            }

            public static void PrintInsurance(IInsurable shipment)
            {
                if (shipment != null)
                {
                    Console.WriteLine("Insurance Cost: " + shipment.CalculateInsurance().ToString("F2") + " EGP");
                }
            }
        }

        // Assignment 04: Driver

        public class Driver
        {
            public int DriverId { get; set; }
            public string FullName { get; set; }
            public string PhoneNumber { get; set; }

            public Driver(int driverId, string fullName, string phoneNumber)
            {
                DriverId = driverId;
                FullName = fullName;
                PhoneNumber = phoneNumber;
            }
        }

        // Assignment 04: DeliveryCenter

        public class DeliveryCenter
        {
            public string CenterName { get; set; }
            public Driver Driver { get; set; }

            private Shipment[] shipments;
            private int count;

            public DeliveryCenter()
            {
                shipments = new Shipment[20];
                count = 0;
            }

            public Shipment this[int index]
            {
                get
                {
                    if (index >= 0 && index < count)
                        return shipments[index];

                    return null;
                }
                set
                {
                    if (index >= 0 && index < count)
                        shipments[index] = value;
                }
            }

            public Shipment this[string trackingCode]
            {
                get
                {
                    for (int i = 0; i < count; i++)
                    {
                        if (shipments[i].TrackingCode == trackingCode)
                            return shipments[i];
                    }

                    return null;
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                if (shipment == null || count >= 20)
                    return false;

                shipments[count] = shipment;
                count++;

                return true;
            }

            public bool RemoveShipment(string trackingCode)
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        for (int j = i; j < count - 1; j++)
                            shipments[j] = shipments[j + 1];

                        count--;
                        shipments[count] = null;

                        return true;
                    }
                }

                return false;
            }

            public void PrintAllShipments()
            {
                Console.WriteLine("Delivery Center");

                if (Driver != null)
                    Console.WriteLine("Driver: " + Driver.FullName);

                for (int i = 0; i < count; i++)
                {
                    Console.WriteLine("--------------------");
                    shipments[i].PrintShipment();
                }
            }

            public void PrintTrackingStatuses()
            {
                for (int i = 0; i < count; i++)
                    Console.WriteLine(shipments[i].GetTrackingStatus());
            }
        }

        // Assignment 04: DeliveryHelper

        public static class DeliveryHelper
        {
            public static void PrintShipmentDetails(Shipment shipment)
            {
                if (shipment != null)
                    shipment.PrintShipment();
            }
        }

        // Assignment 04: CompletedShipment

        public sealed class CompletedShipment : Shipment
        {
            public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                TrackingStatus = "Delivered";
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5); }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("\nCompleted Shipment");
                Console.WriteLine("Tracking Code: " + TrackingCode);
                Console.WriteLine("Description: " + Description);
                Console.WriteLine("Weight: " + Weight + " KG");
                Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
                Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
            }
        }

        // Assignment 04: PriorityInternationalShipment

        public class PriorityInternationalShipment : InternationalShipment
        {
            public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
                : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
            {
            }

            public sealed override void GenerateCustomsReport()
            {
                Console.WriteLine("Priority Customs Report Generated.");
            }
        }
    }

    // Question 7: Static Class

    public static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            Console.WriteLine("------------------------------------------");
        }

        public static void PrintSystemTitle()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Smart Delivery Management System");
            Console.WriteLine("==========================================");
        }
    }

    // Question 8: Extension Methods

    public static class ShipmentExtensions
    {
        public static string GetSummary(this Smart_Delivery.Shipment shipment)
        {
            if (shipment == null)
                return "No shipment available.";

            string shipmentType = shipment.GetType().Name.Replace("Shipment", "");

            return shipment.TrackingCode + " | " + shipmentType + " | " + shipment.Weight + " KG | " + shipment.CurrentTrackingStatus;
        }

        public static bool IsDelivered(this Smart_Delivery.Shipment shipment)
        {
            return shipment != null && shipment.CurrentTrackingStatus == "Delivered";
        }
    }

}
