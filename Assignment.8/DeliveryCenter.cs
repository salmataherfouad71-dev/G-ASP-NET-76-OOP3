using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment._8
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments = new Shipment[20];
        public string centerName { set; get; }
        public Driver Driver { set; get; }
        public Shipment this[int index]
        {
            get
            {
                if (index > 20 || index < 0)
                    return default;
                else
                    return shipments[index];
            }
            set
            {
                if (index >= 0 && index <= 10)
                    shipments[index] = value;
            }
        }
        public Shipment this[string code]
        {
            get
            {
                foreach (Shipment shipment in shipments)
                {
                    if (shipment.TrackingCode == code)
                        return shipment;
                }
                return default;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            int counter = 0;
            foreach (Shipment item in shipments)
            {
                if (string.IsNullOrWhiteSpace(item?.TrackingCode))
                {
                    shipments[counter] = shipment;
                    Console.WriteLine("Shipment Added Successfully!");
                    return true;
                }
                counter++;
            }
            return false;
        }
        public bool RemoveShipment(string code)
        {
            int counter = 0;
            foreach (Shipment item in shipments)
            {
                if (item.TrackingCode == code)
                {
                    shipments[counter] = default;
                    Console.WriteLine("Shipment Removed Successfully!");
                    return true;
                }
                counter++;
            }
            return false;
        }
        public void PrintAllShipments()
        {
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    Console.WriteLine("-----------------");
                    shipment.PrintShipment();
                }
            }
        }
    }
}
