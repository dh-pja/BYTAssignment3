using Calculator;

namespace CalculatorTests;

public class Tests
{    
    [Test]
    public void TestAddition()
    {
        Assert.That(CalculatorImpl.Calculate(5, 3, '+'), Is.EqualTo("8"));
    }
    
    [Test]
    public void TestSubtraction()
    {
        Assert.That(CalculatorImpl.Calculate(5, 3, '-'), Is.EqualTo("2"));
    }
    
    [Test]
    public void TestMultiplication()
    {
        Assert.That(CalculatorImpl.Calculate(5, 3, '*'), Is.EqualTo("15"));
    }
    
    [Test]
    public void TestDivision()
    {
        Assert.That(CalculatorImpl.Calculate(5, 2, '/'), Is.EqualTo("2.5"));
    }
    
    [Test]
    public void TestDivisionByZero()
    {
        Assert.Throws<DivideByZeroException>(() => CalculatorImpl.Calculate(5, 0, '/'));
    }
    
    [Test]
    public void TestInvalidOperation()
    {
        Assert.Throws<ArgumentException>(() => CalculatorImpl.Calculate(5, 3, 'a'));
    }
    
    [Test]
    public void TestLargeNumberMultiplication()
    {
        Assert.That(CalculatorImpl.Calculate(500_000_000_000, 300_000_000_000, '*'), Is.EqualTo("150000000000000000000000"));
    }
    
    [Test]
    public void TestNegativeAddition()
    {
        Assert.That(CalculatorImpl.Calculate(-5, -3, '+'), Is.EqualTo("-8"));
    }
    
    [Test]
    public void TestNegativeSubtraction()
    {
        Assert.That(CalculatorImpl.Calculate(-5, -3, '-'), Is.EqualTo("-2"));
    }
    
    [Test]
    public void TestNegativeMultiplication()
    {
        Assert.That(CalculatorImpl.Calculate(-5, 3, '*'), Is.EqualTo("-15"));
        Assert.That(CalculatorImpl.Calculate(-5, -3, '*'), Is.EqualTo("15"));
    }
    
    [Test]
    public void TestNegativeDivision()
    {
        Assert.That(CalculatorImpl.Calculate(-6, 3, '/'), Is.EqualTo("-2"));
        Assert.That(CalculatorImpl.Calculate(-6, -3, '/'), Is.EqualTo("2"));
    }
    
    [Test]
    public void TestSmallDecimalDivision()
    {
        Assert.That(CalculatorImpl.Calculate(0.0006, 0.0003, '/'), Is.EqualTo("2"));
    }
}