using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp5.Models1
{
    internal class Truck : Vehicle
    {
        private double _loadCapacity;
        public double LoadCapacity { get { return _loadCapacity; } set { _loadCapacity = value; } }

        public Truck(string brand, string model, int year, double loadcapacity) : base(brand, model, year)
        {
            LoadCapacity = loadcapacity;

        }

        public override void GetInfo()
        {
            base.GetInfo();
            Console.WriteLine($"LoadCapacity: {LoadCapacity}");
        }
    }
}
