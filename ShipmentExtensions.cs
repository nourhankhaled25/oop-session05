using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_08
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string status = shipment is ITrackable t ? t.GetTrackingStatus() : "N/A";
            return $"{shipment.TrackingCode} | {shipment.GetType().Name} | {shipment.Weight} KG | {status}";
        }
        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment is ITrackable t)
            {
                return t.GetTrackingStatus() == "Delivered";
            }
            return false;
        }
    }
}
