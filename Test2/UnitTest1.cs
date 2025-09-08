using Lab01;

namespace Test2;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void Point_Constructor_SetsCoordinatesCorrectly()
    {
        // Arrange & Act
        var point = new Point(5, 10);
        
        // Assert
        Assert.That(point.X, Is.EqualTo(5));
        Assert.That(point.Y, Is.EqualTo(10));
    }

    [Test]
    public void Point_Properties_ReturnCorrectValues()
    {
        // Arrange
        var point = new Point(7, 3);
        
        // Act & Assert
        Assert.That(point.X, Is.EqualTo(7));
        Assert.That(point.Y, Is.EqualTo(3));
    }

    [Test]
    public void Point_Properties_AreReadOnly()
    {
        // Arrange
        var point = new Point(1, 2);
        
        // Act & Assert
        Assert.That(point.X, Is.EqualTo(1));
        Assert.That(point.Y, Is.EqualTo(2));
        
        // Свойства только для чтения, нельзя изменить
        // point.X = 5; // Это вызовет ошибку компиляции
    }

    [Test]
    public void Point_Constructor_WithNegativeCoordinates_WorksCorrectly()
    {
        // Arrange & Act
        var point = new Point(-5, -10);
        
        // Assert
        Assert.That(point.X, Is.EqualTo(-5));
        Assert.That(point.Y, Is.EqualTo(-10));
    }

    [Test]
    public void Point_Constructor_WithZeroCoordinates_WorksCorrectly()
    {
        // Arrange & Act
        var point = new Point(0, 0);
        
        // Assert
        Assert.That(point.X, Is.EqualTo(0));
        Assert.That(point.Y, Is.EqualTo(0));
    }
}