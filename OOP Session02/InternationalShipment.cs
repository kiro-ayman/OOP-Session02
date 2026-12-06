using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    internal class InternationalShipment : Shipment
    {
        string destinationCountry;
        decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set { if (!string.IsNullOrEmpty(value))
                    destinationCountry = value; }
        }
        
        public decimal CustomsFee
        {
            get { return customsFee; }
            set { if (value >= 0) customsFee = value; }
        }

        public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

        public InternationalShipment(string trackingCode, string discription, double weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee) : base(trackingCode, discription, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

    }
    
    
}
