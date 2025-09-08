using Lab01;

namespace Test3;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }
    
    [TestCase(1.0, 1.0, 1.0)]
    [TestCase(2.0, 3.0, 6.0)]
    [TestCase(3.0, 4.0, 12.0)]
    public void Test1(double a, double b, double expected)
    {
        Rectangle rect = new Rectangle(a, b);
        Assert.That(rect.Area, Is.EqualTo(expected).Within(0.001));
    }
    
    [TestCase(1.0, 1.0, 4.0)]
    [TestCase(2.0, 3.0, 10.0)]
    [TestCase(3.0, 4.0, 14.0)]
    public void Test2(double a, double b, double expected)
    {
        Rectangle rect = new Rectangle(a, b);
        Assert.That(rect.Perimeter, Is.EqualTo(expected).Within(0.001));
    }
}