namespace OOPDemo;


// ARV (Inheritance)
// =======================
// En basklass (Vehicle) och en subklass (Car).
// Car ärver egenskaper och metoder från Vehicle.
class Vehicle
{
    public string Brand { get; set; } = "";

    public void Start()
    {
        Console.WriteLine($"{Brand} startar motorn.");
    }
}

class Car : Vehicle // Car ärver från Vehicle
{
    public void Honk()
    {
        Console.WriteLine($"{Brand} tutar: Tuuut!");
    }
}

public static class ArvDemo
{
    public static void Run()
    {
        Console.WriteLine("\n--- Arv ---");

        Car car = new Car();
        car.Brand = "BMW";

        car.Start(); // från Vehicle
        car.Honk();  // egen metod i Car
    }
}
