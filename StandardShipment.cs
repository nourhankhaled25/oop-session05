using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_08
{
    internal class StandardShipment : Shipment, ITrackable, IInsurable
    {
       public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string trackingStatus)
             : base(trackingCode, description, weight, deliveryFee, destination)
       {
       }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment ");
            Console.WriteLine("");
            base.PrintShipment();
        }


        public string GetTrackingStatus()
        {
            return $"has been Delivered";
        }

        public decimal CalculateInsurance()
        {
            Console.WriteLine($"Standard Shipment Insurance: {EstimatedCost * 0.05m:F2} EGP");
            return EstimatedCost * 0.05m;

        }

    }
}
