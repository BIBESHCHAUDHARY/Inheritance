namespace Inheritance;

public class Vehicle
{
    public string Brand { get; set; }
    public int Speed { get; set; }

    public Vehicle(string brand, int speed)
    {
        Brand = brand;
        Speed = speed;
    }

    public virtual void Start()
    {
        Console.WriteLine($"{Brand} vehicle is starting...");
    }

    public virtual void Stop()
    {
        Console.WriteLine($"{Brand} vehicle is stopping...");
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Speed: {Speed} km/h");
    }
}

