using System;
using System.Collections.Generic;
using System.Text;

namespace oop_1
{
    internal struct DeliveryAddress
    {
        #region part 2 _ question 1

        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    } 
        #endregion
}
