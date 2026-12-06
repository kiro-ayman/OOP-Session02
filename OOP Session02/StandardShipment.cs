using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string discription, double weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, discription, weight, deliveryFee, destination)
        {
        }


    }
}
