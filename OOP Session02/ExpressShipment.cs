using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    internal class ExpressShipment: Shipment
    {
        decimal extraFee;
        public decimal ExtraFee
        {
            get { return extraFee; }
            set { if (value >= 0) extraFee = value; }
        }
        public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;

       public ExpressShipment(string trackingCode, string discription, double weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base(trackingCode, discription, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
    }
}
