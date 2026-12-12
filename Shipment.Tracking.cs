using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_08
{
    internal partial class Shipment : ITrackable
    {
        private string trackingStatus;
        public string GetTrackingStatus()
        {
            return trackingStatus;
        }
        public void UpdateTrackingStatus()
        {
            OnTrackingStatusChanged("Out For Delivery");
        }
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}\n");
        }
    }
}
