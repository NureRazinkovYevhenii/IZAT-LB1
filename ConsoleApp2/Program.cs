using ConsoleApp2;
using System;
using System.Globalization;

class Program
{
    public static void Main(string[] args)
    {
        if (args.Length != 3)
        {
            Console.WriteLine("Error: Invalid number of arguments");
            return;
        }

        if (!double.TryParse(args[0], NumberStyles.Any, CultureInfo.InvariantCulture, out double a) ||
                !double.TryParse(args[1], NumberStyles.Any, CultureInfo.InvariantCulture, out double b))
        {
            Console.WriteLine("Error: Invalid number format");
            return;
        }

        string op = args[2];

        var calculator = new Calculator();

        try
        {
            double result = calculator.Calculate(a, b, op);

            Console.WriteLine(result.ToString("G15", CultureInfo.InvariantCulture));
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Error: Division by zero");
        }
        catch (ArgumentException)
        {
            Console.WriteLine("Error: Unknown operation");
        }
    }
}