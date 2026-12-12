using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_08
{
    internal class DeliveryAddress
    {
        public string street;
        public string city;
        public int BuildingNumber;
        public DeliveryAddress(string street, string city, int buildingNumber)
        {
            this.street = street;
            this.city = city;
            this.BuildingNumber = buildingNumber;
        }
        public string GetFullAddress()
        {
            return $"{street}, {city}, {BuildingNumber}";
        }


       
    }
}
