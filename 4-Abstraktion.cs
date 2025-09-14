namespace OOPDemo;

// ABSTRAKTION
// =======================
// Abstrakt klass = "mall" som inte kan användas direkt.
// Subklasser måste skriva sin egen version av Pay().
public abstract class Payment
{
    public string Owner { get; set; } = "";
    public abstract void Pay(decimal amount);
}

public class CreditCard : Payment
{
    public override void Pay(decimal amount)
    {
        Console.WriteLine($"{Owner} betalar {amount} kr med kreditkort.");
    }
}

public class PayPal : Payment
{
    public override void Pay(decimal amount)
    {
        Console.WriteLine($"{Owner} betalar {amount} kr via PayPal.");
    }
}

public static class AbstraktionDemo
{
    public static void Run()
    {
        Console.WriteLine("\n--- Abstraktion ---");

        Payment p1 = new CreditCard { Owner = "Alice" };
        Payment p2 = new PayPal { Owner = "Bob" };

        p1.Pay(200);
        p2.Pay(150);
    }
}
