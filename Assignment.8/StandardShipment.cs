using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment._8
{
    internal class StandardShipment:Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {

        }
        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment :");
            base.PrintShipment();
            Console.WriteLine($"Estimated Cost:{EstimatedCost}");
        }
    }
}
