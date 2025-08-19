using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace References_Hurst_Cooper
{
    // This interface defines the properties and methods that any automobile must implement.
    internal interface Iautomobile
    {
        // Properties that must be implemented by any class that implements this interface.
        double Speed { get; }
        // The number of wheels the automobile has.
        int Wheels { get; }
        // The license plate of the automobile.
        string LicensePlate { get; }
        void Stringify();
       
    }
}
