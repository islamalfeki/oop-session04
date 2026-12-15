using oop_session04.DeliverySystem.ShipmentClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session04.DeliverySystem.DeliveryCenterClasses
{
    internal static class DeliveryHelper
    {
       public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }
}
