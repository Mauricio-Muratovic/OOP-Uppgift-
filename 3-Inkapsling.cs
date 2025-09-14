namespace OOPDemo;

// INKAPSLING
// =======================
// Här döljer vi "password" så ingen kan nå det direkt.
// Vi använder metoder för att sätta och kolla lösenordet.
class User
{
    private string password = ""; // går inte att nå utifrån

    public string Name { get; set; } = "";

    public void SetPassword(string pwd)
    {
        password = pwd;
        Console.WriteLine("Lösenord har satts!");
    }

    public bool Login(string pwd)
    {
        return pwd == password;
    }
}

public static class InkapslingDemo
{
    public static void Run()
    {
        Console.WriteLine("\n--- Inkapsling ---");

        var user = new User();
        user.Name = "Alice";
        user.SetPassword("hemligt");

        Console.WriteLine($"Försök med fel lösen: {user.Login("1234")}");
        Console.WriteLine($"Försök med rätt lösen: {user.Login("hemligt")}");
    }
}
