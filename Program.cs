
using System;

class Program
{
    // Converts a number from one base to another
    // Example: ConvertBase("1010", 2, 16)  -> "A"
    public static string ConvertBase(string value, int fromBase, int toBase)
    {
        // Convert the input value to decimal (base 10)
        int decimalValue = Convert.ToInt32(value, fromBase);

        // Convert decimal value to the target base
        return Convert.ToString(decimalValue, toBase).ToUpper();
    }

    static void Main()
    {
        Console.Clear();
        Console.WriteLine("Number Systems: 2(Bin), 8(Oct), 10(Dec), 16(Hex)");
        
        Console.Write("Enter the number: ");
        string value = Console.ReadLine().ToUpper();

        Console.Write("Enter current base (2/8/10/16): ");
        int fromBase = int.Parse(Console.ReadLine());

        Console.Write("Enter target base (2/8/10/16): ");
        int toBase = int.Parse(Console.ReadLine());

        // Convert and print result
        string result = ConvertBase(value, fromBase, toBase);
        Console.WriteLine("Converted: " + result);
    }
}
