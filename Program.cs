using Inheritance;

// Create objects of both derived classes
Car myCar = new Car("Toyota", 120, 5);
Motorcycle myMotorcycle = new Motorcycle("Honda", 150, false);

Console.WriteLine("=== Demonstrating Code Reusability ===\n");

// Call the methods of base class - demonstrating code reusability
Console.WriteLine("--- Car Operations ---");
myCar.Start();        // Base class method
myCar.DisplayInfo();  // Overridden method
myCar.Stop();         // Base class method

Console.WriteLine("\n--- Motorcycle Operations ---");
myMotorcycle.Start();        // Base class method
myMotorcycle.DisplayInfo();  // Overridden method
myMotorcycle.Stop();         // Base class method
