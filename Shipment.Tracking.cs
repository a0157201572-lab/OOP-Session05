using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Assignment_5
{
    

        public partial class Smart_Delivery
    {
        public abstract partial class Shipment
        {
            public string GetTrackingStatus()
            {
                return "Shipment " + TrackingCode + " is " + TrackingStatus + ".";
            }

            public void UpdateTrackingStatus(string newStatus)
            {
                if (!string.IsNullOrWhiteSpace(newStatus) && TrackingStatus != newStatus)
                {
                    TrackingStatus = newStatus;
                    OnTrackingStatusChanged(newStatus);
                }
            }

            partial void OnTrackingStatusChanged(string newStatus);
        }
    }

}


