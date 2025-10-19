namespace SmartTransport_Fleet_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car("Ferrari");
            List<Vehicle> Vehicles = new List<Vehicle>
            {
                new Car("Ferrari") ,
                new Truck("BMW") ,
                new ElectricScooter("Xiaomi")
            };

            foreach (var item in Vehicles)
            {
                item.Start();
                item.Refuel(5.5);
                Console.WriteLine();
            }
        }

        
    }

}
