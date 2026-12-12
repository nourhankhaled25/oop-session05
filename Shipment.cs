using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_08
{
    internal partial class Shipment : ITrackable
    {
            private string trackingCode;
            private string description;
            private decimal weight;
            private decimal deliveryFee;
            public DeliveryAddress destination;
            public static int TotalShipmentsCreated;

            #region Properties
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

            public DeliveryAddress Destination
            {
                get { return destination; }
                set { destination = value; }
            }
            public static int totalShipmentsCreated
            {
                get { return TotalShipmentsCreated; }
            }

        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        #endregion

        #region Constructors
        public Shipment()
            {
                TrackingCode = "Unknown";
                Description = "Unknown";
                Weight = 1;
                DeliveryFee = 50;
                Destination = new DeliveryAddress("Unknown", "Unknown", 0);
                TotalShipmentsCreated++;
            }
            public Shipment(string trackingCode)
            {
                TrackingCode = trackingCode;
                Description = "Unknown";
                Weight = 1;
                DeliveryFee = 50;
                Destination = new DeliveryAddress("Unknown", "Unknown", 0);
                TotalShipmentsCreated++;
            }

            public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;
                TotalShipmentsCreated++;
            }

            static Shipment()
            {
                TotalShipmentsCreated = 0;
                Console.WriteLine("Shipment System Initialized");
                Console.WriteLine("---------------------------------------");
            }

        #endregion

        #region Methods
            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                {
                    DeliveryFee = newFee;
                }
            }

        public virtual void PrintShipment()
        {

            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public decimal WeightUpdated(decimal newWeight)
            {
                if (newWeight > 0)
                {
                    Weight = newWeight;
                }
                return Weight;
            }

            public decimal WeightUpdated(int extraPacking)
            {
                if (extraPacking > 0)
                {
                    Weight += extraPacking;
                }
                return Weight;
            }

        public Shipment CopyShipment()
        {
            Shipment copy = new Shipment();
            copy.description= this.description;
            copy.destination = this.destination;
            copy.Weight = this.Weight;
            copy.trackingCode = this.TrackingCode;
            copy.deliveryFee = this.DeliveryFee;
            return copy;
        }
        public Shipment ShallowCopy()
        {
            Shipment copy = (Shipment)this.MemberwiseClone();
            return copy;
        }
        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)this.MemberwiseClone();
            copy.destination = new DeliveryAddress(destination.street, destination.city, destination.BuildingNumber);
            return copy;
        }

       public static int GetTotalShipmentsCreated()
       {
            return TotalShipmentsCreated;
       }
        partial void OnTrackingStatusChanged(string newStatus);

        #endregion
    }
}
