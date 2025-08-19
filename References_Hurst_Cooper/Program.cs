namespace References_Hurst_Cooper
{
    internal class Program
    {
        // The Main method serves as the entry point for the program.
        static void Main(string[] args)
        {
            // Create instances of Sedan and Truck, demonstrating polymorphism through the Iautomobile interface.
            Sedan myFirstSedan = new Sedan(0);
            Iautomobile myAutomobile = myFirstSedan;

            // Demonstrating that the Sedan class can be treated as an Iautomobile.
            Sedan myOtherSedan = new Sedan(0);

            myFirstSedan.IncreaseSpeed();
            Console.WriteLine(myFirstSedan.Speed);
            Console.WriteLine(myAutomobile.Speed);
            Console.WriteLine(myFirstSedan.Equals(myAutomobile));

            // Demonstrating that the Sedan class can be treated as an Iautomobile.
            myOtherSedan.IncreaseSpeed();
            Console.WriteLine(myFirstSedan.Speed);
            Console.WriteLine(myOtherSedan.Speed);
            Console.WriteLine(myFirstSedan.Equals(myOtherSedan));

            Truck myTruck = new Truck(50, 500, "Th3K1ng5Char10t");

            // Demonstrating polymorphism with the Truck class.
            myFirstSedan.Stringify();
            myOtherSedan.Stringify();
            myAutomobile.Stringify();
            myTruck.Stringify();

        }
    }
}
