using System;
using System.Collections.Generic;
using System.Text;

namespace oop_1
{
    internal struct DeliveryCenter

    {
        private Shipment[] shipments;
            private int count;

            public DeliveryCenter()
            {
                shipments = new Shipment[10];
                count = 0;
            }

            public Shipment this[int index]
            {
                get
                {
                    if (index >= 0 && index < count)
                        return shipments[index];

                    return default(Shipment);
                }

                set
                {
                    if (index >= 0 && index < count)
                        shipments[index] = value;
                }
            }

            public Shipment this[string trackingCode]
            {
                get
                {
                    for (int i = 0; i < count; i++)
                    {
                        if (shipments[i].TrackingCode == trackingCode)
                            return shipments[i];
                    }

                    return default(Shipment);
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                if (count >= shipments.Length)
                    return false;

                shipments[count] = shipment;
                count++;

                return true;
            }
        }
    
}
