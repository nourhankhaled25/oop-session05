using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_08
{
    internal class InternationalShipment : Shipment, ITrackable, IInsurable
    {
            private string DestinationCountry;
            private decimal CustomsFee;
            public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee, string trackingStatus)
               : base(trackingCode, description, weight, deliveryFee, destination)
            {
                DestinationCountry = destinationCountry;
                CustomsFee = customsFee;
            }
            public string destinationCountry
            {
                private set { if (!string.IsNullOrWhiteSpace(value)) DestinationCountry = value; }

                get { return DestinationCountry; }
            }
            public decimal customsFee
            {
                set
                {
                    if (CustomsFee <= 0)

                        CustomsFee = value;
                }
                get { return CustomsFee; }
            }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\nInternational Shipment");
            Console.WriteLine();
            base.PrintShipment();
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report for {TrackingCode} - Country: {DestinationCountry}");
        }


        public string GetTrackingStatus()
        {
            return $"Delivered";
        }

        public decimal CalculateInsurance()
        {
            Console.WriteLine($"International Shipment Insurance: {EstimatedCost * 0.12m:F2} EGP");
            return EstimatedCost * 0.12m;

        }

      
    }
}
