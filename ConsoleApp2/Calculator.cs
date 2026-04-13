using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2;

using System;

public class Calculator
{
    public double Calculate(double a, double b, string op)
    {
        return op switch
        {
            "+" => a + b,
            "-" => a - b,
            "*" => a * b,
            "/" => b == 0
                ? throw new DivideByZeroException()
                : a / b,
            _ => throw new ArgumentException("Unknown operation")
        };
    }
}