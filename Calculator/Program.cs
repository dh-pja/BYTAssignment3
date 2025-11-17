namespace Calculator;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine($"5 + 3 = {CalculatorImpl.Calculate(5, 3, '+')}");
        Console.WriteLine($"5 - 3 = {CalculatorImpl.Calculate(5, 3, '-')}");
        Console.WriteLine($"5 * 3 = {CalculatorImpl.Calculate(5, 3, '*')}");
        Console.WriteLine($"5 / 2 = {CalculatorImpl.Calculate(5, 2, '/')}");
        
        Console.Write("5 / 0 = ");
        try { Console.WriteLine(CalculatorImpl.Calculate(5, 0, '/')); }
        catch (Exception ex) { Console.WriteLine(ex.Message); }
        
        Console.Write("5 a 3 = ");
        try { Console.WriteLine(CalculatorImpl.Calculate(5, 3, 'a')); }
        catch (Exception ex) { Console.WriteLine(ex.Message); }
        
        Console.Write("500_000_000 * 300_000_000 = ");
        Console.WriteLine(CalculatorImpl.Calculate(500_000_000, 300_000_000, '*'));
    }
}