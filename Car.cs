using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartTransport_Fleet_Management_System
{
    internal class Car : Vehicle
    {
        public Car(string model) : base(model)
        {

        }

        public override void Start()
        {
            Console.WriteLine($"Car {Model} engine started.");
        }

        public override void Refuel(double amount)
        {
            if (amount > 0)
            {
                Fuel += amount;
            }
            Console.WriteLine($"Car {Model} refuel successfully. Total fuel: {Fuel}L");
        }

    }
}
