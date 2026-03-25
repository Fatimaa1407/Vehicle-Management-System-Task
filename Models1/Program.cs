namespace ConsoleApp5.Models1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Garage garage = new Garage();

            Console.WriteLine("Car:");
            Console.Write("Brand:");
            string carBrand = Console.ReadLine();
            Console.Write("Model:");
            string carModel = Console.ReadLine();
            Console.Write("Year:");
            int carYear = int.Parse(Console.ReadLine());
            Console.Write("FuelType1:");
            string carFuelType = Console.ReadLine();
            Console.Write("DoorCount:");    
            int doorcount = int.Parse(Console.ReadLine());

            Car car = new Car(carBrand, carModel, carYear, carFuelType, doorcount);
            garage.AddVehicle(car);

            Console.WriteLine("Motorcycle:");
            Console.Write("Brand:");
            string motoBrand = Console.ReadLine();
            Console.Write("Model:");
            string motoModel = Console.ReadLine();
            Console.Write("Year:");
            int motoYear = int.Parse(Console.ReadLine());
            Console.Write("FuelType2:");
            string motoFueltype = Console.ReadLine();
            Console.Write("EngineSize:");
            double engineSize = double.Parse(Console.ReadLine());

            Motorcycle motorcycle = new Motorcycle(motoBrand, motoModel, motoYear, motoFueltype, engineSize);
            garage.AddVehicle(motorcycle);

            Console.WriteLine("Truck");
            Console.Write("Brand:");
            string truckBrand = Console.ReadLine();
            Console.Write("Model:");
            string truckModel = Console.ReadLine();
            Console.Write("Year:");
            int truckYear = int.Parse(Console.ReadLine());
            Console.Write("loadCapacity:"); 
            double loadCapacity = double.Parse(Console.ReadLine());

            Truck truck = new Truck(truckBrand, truckModel, truckYear, loadCapacity);
            garage.AddVehicle(truck);

            Console.WriteLine("All vehicles:");
            garage.ShowAllVehicles();
            Console.ReadLine();

        }
    }
}
