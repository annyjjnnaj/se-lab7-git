using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Student Information ===");

        Console.Write("Enter your name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter your group: ");
        string group = Console.ReadLine() ?? "";

        Console.WriteLine("\n--- Student Data ---");
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Group: {group}");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}