using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartTransport_Fleet_Management_System
{
    internal class Vehicle
    {
        public string Model { get; }
        private double _fuel;

        protected double Fuel
        {
            get { return _fuel; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Fuel can not be negative.");
                    return;
                }
                _fuel = value;
            }
        }

        public Vehicle(string model)
        {
            Model = model;
            _fuel = 75;
        }

        public virtual void Start()
        {
            Console.WriteLine($"{Model} started!");
        }

        public virtual void Refuel(double amount)
        {
            if (amount > 0)
            {
                _fuel += amount;
            }
            Console.WriteLine($"{Model} refueled successfully. Total fuel: {Fuel}L");
        }

        public void ShowStatus()
        {
            Console.WriteLine($"the model is {Model}, and the Fuel is {Fuel}");
        }



    }
}
