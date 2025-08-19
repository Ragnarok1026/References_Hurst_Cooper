using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace References_Hurst_Cooper
{
    // The Truck class implements the Iautomobile interface, defining properties and methods for a truck automobile.
    internal class Truck : Iautomobile
    {
        // Properties defined by the Iautomobile interface.
        public double Speed { get; private set; }

        // The number of wheels the truck has, which is determined by its weight.
        public int Wheels { get; private set; }

        // The license plate of the truck, which is set during construction.
        public string LicensePlate { get; private set; }

        // The weight of the truck, which is set during construction.
        public double Wieght { get; }

        // Constructor that initializes the Truck with speed, weight, and license plate.
        public Truck(double speedParem, double weightParem, string licenseNum)
        {
            Speed = speedParem;
            Wieght = weightParem;
            LicensePlate = licenseNum;

            if(weightParem < 400)
            {
                Wheels = 8;
            }
            else
            {
                Wheels = 12;
            }
        }


        public void Stringify()
        {
            Console.WriteLine($"The Truck is traveling at a speed of {Speed} on {Wheels} wheels, with a License Plate number of {LicensePlate}!");
        }
        // Method to increase the speed of the Truck.
        public void IncreaseSpeed()
        {
            Speed += 5;
        }
        public void DecreaseSpeed()
        {
            Speed -= 5;
        }
    }
}
