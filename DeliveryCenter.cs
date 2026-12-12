using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_08
{
    internal class DeliveryCenter
    {
            private string centerName;
            private Shipment[] shipments;
            public Driver driver { get; set; }

            public DeliveryCenter(string CenterName)
            {
                centerName = CenterName;
                shipments = new Shipment[20];
            }

            public Shipment this[int index]
            {
                get
                {
                    if (index < 0 || index >= shipments.Length)
                        return default;

                    return shipments[index];
                }
                set
                {
                    if (index < 0 || index >= shipments.Length)
                        return;

                    shipments[index] = value;
                }
            }

            public Shipment this[string trackingCode]
            {
                get
                {
                    foreach (Shipment shipment in shipments)
                    {
                        if (shipment != null && shipment.TrackingCode == trackingCode)
                            return shipment;
                    }
                    return default;
                }
            }

            public bool AddShipment(Shipment ship)
            {
                if (ship == null)
                    return false;

                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] == null)
                    {
                        shipments[i] = ship;
                        return true;
                    }
                }
                return false;
            }

            public bool RemoveShipment(string trackingCode)
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                    {
                        shipments[i] = null;
                        return true;
                    }
                }
                return false;
            }

        public void PrintAllShipments()
        {
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();

                }
            }
        }
        public void PrintTrackingStatuses()
           {
               foreach (ITrackable shipment in shipments)
               {
                   if (shipment != null)
                   {
                       Console.WriteLine(shipment.GetTrackingStatus());
                   }
               }
           }
    }
}
