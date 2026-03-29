using System;

// Class generic dengan parameter <T>
public class DataGeneric<T>
{
    public T Data { get; set; }

    // Constructor
    public DataGeneric(T data)
    {
        this.Data = data;
    }

    // Method untuk nge-print data
    public void PrintData()
    {
        Console.WriteLine($"Data yang tersimpan adalah: {this.Data}");
    }
}

public class Program
{
    public static void Main()
    {
        // Mengisi data dengan NIM lu
        DataGeneric<string> dataNIM = new DataGeneric<string>("103022400079");
        dataNIM.PrintData();
    }
}