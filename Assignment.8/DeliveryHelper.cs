using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment._8
{
    internal static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            Console.WriteLine("-------------------");
            Console.WriteLine("Print from Delivery Helper:");
            shipment.PrintShipment();
        }
    }
}
