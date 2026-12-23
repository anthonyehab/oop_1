using System;
using System.Collections.Generic;
using System.Text;

namespace oop_1
{
    internal struct Shipment
    {
        
            private string trackingCode;
            private string description;
            private decimal weight;
            private decimal deliveryFee;

            public string TrackingCode
            {
                get { return trackingCode; }
                private set
                {
                    if (TrackingCode!=null)
                        trackingCode = value;
                }
            }

            public string Description
            {
                get { return description; }
                set
                {
                    if (description != null)
                        description = value;
                }
            }

            public decimal Weight
            {
                get { return weight; }
                set
                {
                    if (value > 0)
                        weight = value;
                }
            }

            public decimal DeliveryFee
            {
                get { return deliveryFee; }
                private set
                {
                    if (value > 0)
                        deliveryFee = value;
                }
            }

            public DeliveryAddress Destination { get; set; }

            public decimal EstimatedCost
            {
                get
                {
                    return DeliveryFee + (Weight * 5);
                }
            }

            public Shipment(string trackingCode)
                : this(
                    trackingCode,
                    "Unknown",
                    1,
                    50,
                    default(DeliveryAddress))
            {
            }

            public Shipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                DeliveryAddress destination)
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    throw new ArgumentException("Invalid Tracking Code");

                if (string.IsNullOrWhiteSpace(description))
                    throw new ArgumentException("Invalid Description");

                if (weight <= 0)
                    throw new ArgumentException("Weight must be greater than 0");

                if (deliveryFee <= 0)
                    throw new ArgumentException("Delivery Fee must be greater than 0");

                this.trackingCode = trackingCode;
                this.description = description;
                this.weight = weight;
                this.deliveryFee = deliveryFee;
                this.Destination = destination;
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                    DeliveryFee = newFee;
            }

            public void PrintShipment()
            {
                Console.WriteLine($"Tracking Code: {TrackingCode}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Weight: {Weight} KG");
                Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
                Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            }
        }
    }

