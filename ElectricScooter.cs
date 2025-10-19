using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartTransport_Fleet_Management_System
{
    internal class ElectricScooter : Vehicle
    {
        private double _batteryLevel;

        public ElectricScooter(string model) : base(model)
        {
            _batteryLevel = 76;
        }

        public override void Start()
        {
            Console.WriteLine($"Scooter {Model} powered ON silently.");
        }

        public override void Refuel(double amount)
        {
            if (amount > 0 && amount + _batteryLevel < 100)
            {
                _batteryLevel += amount;
            }
            Console.WriteLine($"Scooter {Model} charged. Battery at {_batteryLevel}%.");
        }

    }
}
