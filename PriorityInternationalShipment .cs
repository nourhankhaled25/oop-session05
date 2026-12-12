using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_08
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
       
            public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee, string trackingStatus)
                : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee, trackingStatus)
            {
            }

            public sealed override void GenerateCustomsReport()
            {
                base.GenerateCustomsReport();
                Console.WriteLine("Priority shipment applied successfully.");
            }
        
    }
}
