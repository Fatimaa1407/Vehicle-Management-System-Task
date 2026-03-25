using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp5.Models1
{
    internal class Car : Vehicle
    {
        private string _fuelType;
        public string FuelType { get { return _fuelType; } set { _fuelType = value; } }
        private int _doorCount;
        public int DoorCount { get { return _doorCount; } set { _doorCount = value; } }

        public Car(string brand, string model, int year, string fueltype, int doorcount) : base(brand, model, year)
        {
            FuelType= fueltype;
            DoorCount = doorcount;
             
        }

        public override void GetInfo()
        {
            base.GetInfo();
            Console.WriteLine($"FuelType: {FuelType}, Doors: {DoorCount}");
            
        }


    }
}
