namespace OOPDemo;

// POLYMORFISM
// =======================
// Samma metodnamn (StartaMotor) men olika beteenden.
// Basklass = VehiclePolymorfism
// Barnklasser = Bil och Motorcykel
public class VehiclePolymorfism
{
    public virtual void StartaMotor()
    {
        Console.WriteLine("Vehicle motor start");
    }
}

public class Bil : VehiclePolymorfism
{
    public override void StartaMotor()
    {
        Console.WriteLine("Bil motor start");
    }
}

public class Motorcykel : VehiclePolymorfism
{
    public override void StartaMotor()
    {
        Console.WriteLine("Motorcykel motor start");
    }
}

public static class PolymorfismDemo
{
    public static void Run()
    {
        Console.WriteLine("\n--- Polymorfism ---");

        VehiclePolymorfism v = new VehiclePolymorfism();
        v.StartaMotor(); // Vehicle-version

        Bil bil = new Bil();
        bil.StartaMotor(); // Bil-version

        Motorcykel mc = new Motorcykel();
        mc.StartaMotor(); // Motorcykel-version
    }
}
