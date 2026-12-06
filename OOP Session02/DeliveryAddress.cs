using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    internal struct DeliveryAddress
    {
        private string _city;

        public string City
        {
            get;
            set;
        }
        private string _street;
        public string Street
        {
            get;
            set;
        }
        private int _buildingNumber;

        public int BuildingNumber
        {
            get;
            set;
        }
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"City: {City}, Street: {Street}, Building Number: {BuildingNumber}";
        }
    }
}
