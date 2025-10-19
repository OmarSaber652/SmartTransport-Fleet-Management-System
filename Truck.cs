using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartTransport_Fleet_Management_System
{
    internal class Truck : Vehicle
    {
        private double _cargoWeight;

        public Truck(string model) : base(model)
        {
            _cargoWeight = 0;
        }

        public void LoadCargo(double weight)
        {
            _cargoWeight += weight;
        }

        public override void Start()
        {
            Console.WriteLine($"Truck {Model} warming up... ready for heavy load.");
        }

        public override void Refuel(double amount)
        {
            double halfAmount = amount / 2;
            if (halfAmount > 0)
            {
                
                Fuel += halfAmount;
            }
            Console.WriteLine($"Truck {Model} refueled slowly. Added {halfAmount}L. Total fuel: 110L");
        }

    }
}
