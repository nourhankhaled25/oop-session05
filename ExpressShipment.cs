using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_08
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
            private decimal ExtraFee;
            public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee, string trackingStatus)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                ExtraFee = extraFee;
            }

            public decimal extraFee
            {
                set
                {
                    if (ExtraFee <= 0)

                        ExtraFee = value;
                }
                get { return ExtraFee; }
            }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\nExpress Shipment");
            Console.WriteLine();
            base.PrintShipment();
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
        }
        public string GetTrackingStatus()
        {
            return $"is Ready";
        }

        public decimal CalculateInsurance()
        {
            Console.WriteLine($"Express Shipment Insurance: {EstimatedCost * 0.08m:F2} EGP");
            return EstimatedCost * 0.08m;

        }

       
    }
}
