using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    internal class Shipment
    {
        string _trackingCode;
        public string TrackingCode
        {
            get { return _trackingCode; }
        }

        string _discription;
        public string Discription
        {
            get { return _discription; }
            set { if (!string.IsNullOrEmpty(value)) _discription = value; }
        }

        double _weight;
        public double Weight
        {
            get { return _weight; }
            set { if (value > 0) _weight = value; }
        }

        decimal _deliveryFee;
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set { if (value >= 0) _deliveryFee = value; }
        }

        DeliveryAddress _destination;
        public DeliveryAddress Destination
        {
            get { return _destination; }
            set { _destination = value; }
        }
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (decimal)Weight * 5; }
        }

        public Shipment(string trackingCode)
        {
            _trackingCode = trackingCode;
            _discription = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            Destination = default;
        }

        public Shipment(string trackingCode, string discription, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            if (string.IsNullOrEmpty(trackingCode))
                throw new ArgumentException("Tracking code cannot be null or empty");

            if (string.IsNullOrEmpty(discription))
                throw new ArgumentException("Description cannot be null or empty");

            if (weight <= 0)
                throw new ArgumentException("Weight must be greater than zero");

            if (deliveryFee <= 0)
                throw new ArgumentException("Delivery fee cannot be negative");

            _trackingCode = trackingCode;
            Discription = discription;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Discription}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination City: {Destination.City}");
            Console.WriteLine($"Destination Street: {Destination.Street}");
            Console.WriteLine("Estimated Cost: " + EstimatedCost);
            Console.WriteLine("----------------------------");
        }
    }
}
