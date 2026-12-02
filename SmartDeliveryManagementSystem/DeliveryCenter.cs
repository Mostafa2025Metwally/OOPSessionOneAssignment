using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryManagementSystem
{

     //Part 02 : Practical===================================================================================================================================

    //3. Create a DeliveryCenter struct ===========================================================================================
    public struct DeliveryCenter
    {
        private Shipment[] _shipments;

        public DeliveryCenter()
        {
            _shipments = new Shipment[10];
        }


        //Add Method named AddShipment___________________________________________________________
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < 10; i++)
            {
                if (string.IsNullOrEmpty(_shipments[i].TrackingCode))
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

    }
}
