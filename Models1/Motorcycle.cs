using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp5.Models1
{
    internal class Motorcycle : Vehicle
    {
        private string _fuelType;
        public string FuelType { get { return _fuelType; } set { _fuelType = value; } }
        private double _engineSize;
        public double EngineSize { get { return _engineSize; } set { _engineSize = value; } }

        public Motorcycle(string brand, string model, int year, string fueltype, double enginesize) : base(brand, model, year)
        {
            FuelType = fueltype;
            EngineSize = enginesize;

        }

        public override void GetInfo()
        {
            base.GetInfo();
            Console.WriteLine($"FuelType: {FuelType}, EngineSize: {EngineSize}");

        }
    }
}
