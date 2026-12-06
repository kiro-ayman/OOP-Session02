using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    internal class DeliveryCenter
    {

        string currentName;
        public string CurrentName
        {
            get { return currentName; }
            set { if (!string.IsNullOrEmpty(value)) currentName = value; }
        }
        private Shipment[] shipments = new Shipment[20];
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return null;

            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                foreach (Shipment shipment in shipments)
                {
                    if (trackingCode == shipment.TrackingCode)
                    {
                        return shipment;
                    }

                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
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
            Console.WriteLine($"Delivery Center: {CurrentName}");
            Console.WriteLine("================================");
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    Console.WriteLine($"Tracking Code: {shipment.TrackingCode}, Description: {shipment.Discription}, Weight: {shipment.Weight}, Delivery Fee: {shipment.DeliveryFee}, Destination: {shipment.Destination.GetFullAddress()}, Estimated Cost: {shipment.EstimatedCost}");
                    Console.WriteLine("----------------------------");

                }
            }
        }

    }
}
