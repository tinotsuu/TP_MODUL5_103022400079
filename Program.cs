using System;

public class HaloGeneric
{
    public void SapaUser<T>(T user)
    {
        Console.WriteLine($"Halo user {user}");
    }
}
public class DataGeneric<T>
{
    public T Data { get; set; }

    public DataGeneric(T data)
    {
        this.Data = data;
    }
    public void PrintData()
    {
        Console.WriteLine($"Data yang tersimpan adalah: {this.Data}");
    }
}
public class Program
{
    public static void Main()
    {
        HaloGeneric sapaan = new HaloGeneric();
        sapaan.SapaUser<string>("Petrus");
        DataGeneric<string> dataNIM = new DataGeneric<string>("103022400079");
        dataNIM.PrintData();
    }
}