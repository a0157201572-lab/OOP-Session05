using System;
using System.Collections.Generic;
using System.Text;
using static OOP_Assignment_5.Smart_Delivery;

namespace OOP_Assignment_5
{


    public partial class Smart_Delivery
    {
        public abstract partial class Shipment : ITrackable
        {
            private string trackingCode;
            private string description;
            private decimal weight;
            private decimal deliveryFee;

            // Question 4: Static Field

            public static int TotalShipmentsCreated;

            // Question 5: Static Constructor

            static Shipment()
            {
                TotalShipmentsCreated = 0;
                Console.WriteLine("Shipment System Initialized");
            }

            public DeliveryAddress Destination { get; set; }

            public string TrackingCode
            {
                get { return trackingCode; }
                private set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        trackingCode = value;
                }
            }

            public string Description
            {
                get { return description; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        description = value;
                }
            }

            public decimal Weight
            {
                get { return weight; }
                set
                {
                    if (value > 0)
                        weight = value;
                }
            }

            public decimal DeliveryFee
            {
                get { return deliveryFee; }
                private set
                {
                    if (value > 0)
                        deliveryFee = value;
                }
            }

            protected string TrackingStatus { get; set; }

            public string CurrentTrackingStatus
            {
                get { return TrackingStatus; }
            }

            public Shipment(string trackingCode)
            {
                this.trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "Unknown" : trackingCode;
                description = "Unknown";
                weight = 1;
                deliveryFee = 50;
                Destination = new DeliveryAddress("Unknown", "Unknown", 0);
                TrackingStatus = "In Transit";

                TotalShipmentsCreated++;
            }

            public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            {
                this.trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "Unknown" : trackingCode;
                this.description = string.IsNullOrWhiteSpace(description) ? "Unknown" : description;
                this.weight = weight > 0 ? weight : 1;
                this.deliveryFee = deliveryFee > 0 ? deliveryFee : 50;
                Destination = destination ?? new DeliveryAddress("Unknown", "Unknown", 0);
                TrackingStatus = "In Transit";

                TotalShipmentsCreated++;
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                    DeliveryFee = newFee;
            }

            public void UpdateWeight(decimal newWeight)
            {
                if (newWeight > 0)
                    Weight = newWeight;
            }

            public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
            {
                if (newWeight > 0 && extraPackingWeight >= 0)
                    Weight = newWeight + extraPackingWeight;
            }

            // Question 1: Object Copying

            public Shipment CopyShipment()
            {
                return DeepCopy();
            }

            // Question 2: Shallow Copy

            public Shipment ShallowCopy()
            {
                return (Shipment)MemberwiseClone();
            }

            // Question 3: Deep Copy

            public Shipment DeepCopy()
            {
                Shipment copiedShipment = (Shipment)MemberwiseClone();

                if (Destination != null)
                {
                    copiedShipment.Destination = new DeliveryAddress(
                        Destination.City,
                        Destination.Street,
                        Destination.BuildingNumber);
                }

                return copiedShipment;
            }

            // Question 6: Static Method

            public static int GetTotalShipmentsCreated()
            {
                return TotalShipmentsCreated;
            }

            public abstract decimal EstimatedCost { get; }

            public abstract void PrintShipment();

            // Question 10: Partial Method Implementation

            partial void OnTrackingStatusChanged(string newStatus)
            {
                Console.WriteLine("Tracking status changed to: " + newStatus);
            }
        }
    }
}

