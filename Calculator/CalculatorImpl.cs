using System.Globalization;
using System.Numerics;

namespace Calculator;

public static class CalculatorImpl
{
    public static string Calculate(double a, double b, char operation)
    {
        var aBi = new BigInteger(a);
        var bBi = new BigInteger(b);
        
        return operation switch
        {
            '+' => (aBi + bBi).ToString(),
            '-' => (aBi - bBi).ToString(),
            '*' => (aBi * bBi).ToString(),
            '/' => b == 0 ? throw new DivideByZeroException("Division by zero is not allowed.") : (a / b).ToString(CultureInfo.InvariantCulture),
            _ => throw new ArgumentException($"Invalid operation '{operation}'. Supported operations are +, -, *, /.")
        };
    }
}