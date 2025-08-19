using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace References_Hurst_Cooper
{
    // The Sedan class implements the Iautomobile interface, defining properties and methods for a sedan automobile.
    internal class Sedan : Iautomobile
    {
        // Properties defined by the Iautomobile interface.
        public double Speed { get; private set; }

        // The number of wheels the sedan has, which is fixed at 4.
        public int Wheels { get; private set; }

        // The license plate of the sedan, which is set to a default value.
        public string LicensePlate { get; private set; }

        // Constructor that initializes the Sedan with a speed and sets the number of wheels and license plate.
        public Sedan(double speed)
        {
            Wheels = 4;
            Speed = speed;
            LicensePlate = "Sedan123";
        }
        // Override the Equals method to compare two Sedan objects based on their Speed and LicensePlate.
        public void Stringify()
        {
            Console.WriteLine($"The Sedan is traveling at a speed of {Speed} on {Wheels} wheels, with a License Plate number of {LicensePlate}.");
        }

        // Method to increase the speed of the Sedan.
        public void IncreaseSpeed()
        {
            // Increase the speed of the sedan by 5 units.
            Speed += 5;
        }
        public void DecreaseSpeed()
        {
            // Decrease the speed of the sedan by 5 units.
            Speed -= 5;
        }
    }
}
