using System;

public class HaloGeneric
{
    // Method generic dengan parameter <T>
    public void SapaUser<T>(T user)
    {
        Console.WriteLine($"Halo user {user}");
    }
}

public class Program
{
    public static void Main()
    {
        HaloGeneric sapaan = new HaloGeneric();

        // Memanggil method generic dengan tipe string dan nama panggilan lu
        sapaan.SapaUser<string>("Petrus");
    }
}