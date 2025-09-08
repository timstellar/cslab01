using Lab01;

namespace Test1;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void LengthSide_CalculateDistanceBetweenTwoPoints_ReturnsCorrectValue()
    {
        // Arrange
        var figure = CreateTestTriangle();
        Point A = new Point(0, 0);
        Point B = new Point(3, 4);
        
        // Act
        double result = figure.LengthSide(A, B);
        
        // Assert
        Assert.That(result, Is.EqualTo(5.0).Within(0.001));
    }

    [Test]
    public void LengthSide_SamePoints_ReturnsZero()
    {
        // Arrange
        var figure = CreateTestTriangle();
        Point A = new Point(2, 2);
        Point B = new Point(2, 2);
        
        // Act
        double result = figure.LengthSide(A, B);
        
        // Assert
        Assert.That(result, Is.EqualTo(0.0).Within(0.001));
    }

    [Test]
    public void LengthSide_VerticalLine_ReturnsCorrectDistance()
    {
        // Arrange
        var figure = CreateTestTriangle();
        Point A = new Point(0, 0);
        Point B = new Point(0, 5);
        
        // Act
        double result = figure.LengthSide(A, B);
        
        // Assert
        Assert.That(result, Is.EqualTo(5.0).Within(0.001));
    }

    [Test]
    public void LengthSide_HorizontalLine_ReturnsCorrectDistance()
    {
        // Arrange
        var figure = CreateTestTriangle();
        Point A = new Point(0, 0);
        Point B = new Point(5, 0);
        
        // Act
        double result = figure.LengthSide(A, B);
        
        // Assert
        Assert.That(result, Is.EqualTo(5.0).Within(0.001));
    }

    [Test]
    public void PerimeterCalculator_Triangle_ReturnsCorrectPerimeter()
    {
        // Arrange
        Point p1 = new Point(0, 0);
        Point p2 = new Point(0, 3);
        Point p3 = new Point(4, 0);
        var triangle = new Figure(p1, p2, p3);
        
        // Act
        double perimeter = triangle.PerimeterCalculator();
        
        // Assert
        Assert.That(perimeter, Is.EqualTo(12.0).Within(0.001)); // 3 + 4 + 5 = 12
    }

    [Test]
    public void PerimeterCalculator_Square_ReturnsCorrectPerimeter()
    {
        // Arrange
        Point p1 = new Point(0, 0);
        Point p2 = new Point(0, 2);
        Point p3 = new Point(2, 2);
        Point p4 = new Point(2, 0);
        var square = new Figure(p1, p2, p3, p4);
        
        // Act
        double perimeter = square.PerimeterCalculator();
        
        // Assert
        Assert.That(perimeter, Is.EqualTo(8.0).Within(0.001)); // 2 + 2 + 2 + 2 = 8
    }

    [Test]
    public void PerimeterCalculator_Rectangle_ReturnsCorrectPerimeter()
    {
        // Arrange
        Point p1 = new Point(0, 0);
        Point p2 = new Point(0, 3);
        Point p3 = new Point(5, 3);
        Point p4 = new Point(5, 0);
        var rectangle = new Figure(p1, p2, p3, p4);
        
        // Act
        double perimeter = rectangle.PerimeterCalculator();
        
        // Assert
        Assert.That(perimeter, Is.EqualTo(16.0).Within(0.001)); // 3 + 5 + 3 + 5 = 16
    }

    [Test]
    public void PerimeterCalculator_Pentagon_ReturnsPositiveValue()
    {
        // Arrange
        Point p1 = new Point(0, 0);
        Point p2 = new Point(0, 1);
        Point p3 = new Point(1, 2);
        Point p4 = new Point(2, 1);
        Point p5 = new Point(2, 0);
        var pentagon = new Figure(p1, p2, p3, p4, p5);
        
        // Act
        double perimeter = pentagon.PerimeterCalculator();
        
        // Assert
        Assert.That(perimeter, Is.GreaterThan(0));
    }

    [Test]
    public void Constructor_ThreePoints_CreatesTriangleWithCorrectName()
    {
        // Arrange & Act
        var figure = new Figure(
            new Point(0, 0), 
            new Point(0, 1), 
            new Point(1, 0)
        );
        
        // Assert
        Assert.That(figure.Name, Is.EqualTo("Triangle"));
        Assert.That(figure.GetPointsCount(), Is.EqualTo(3));
    }

    [Test]
    public void Constructor_FourPoints_CreatesQuadrilateralWithCorrectName()
    {
        // Arrange & Act
        var figure = new Figure(
            new Point(0, 0), 
            new Point(0, 1), 
            new Point(1, 1),
            new Point(1, 0)
        );
        
        // Assert
        Assert.That(figure.Name, Is.EqualTo("Quadrilateral"));
        Assert.That(figure.GetPointsCount(), Is.EqualTo(4));
    }

    [Test]
    public void Constructor_FivePoints_CreatesPentagonWithCorrectName()
    {
        // Arrange & Act
        var figure = new Figure(
            new Point(0, 0), 
            new Point(0, 1), 
            new Point(1, 2),
            new Point(2, 1),
            new Point(2, 0)
        );
        
        // Assert
        Assert.That(figure.Name, Is.EqualTo("Pentagon"));
        Assert.That(figure.GetPointsCount(), Is.EqualTo(5));
    }

    [Test]
    public void NameProperty_CanBeSetAndGet()
    {
        // Arrange
        var figure = CreateTestTriangle();
        
        // Act
        figure.Name = "Custom Figure";
        string result = figure.Name;
        
        // Assert
        Assert.That(result, Is.EqualTo("Custom Figure"));
    }

    [Test]
    public void NameProperty_CanBeChangedMultipleTimes()
    {
        // Arrange
        var figure = CreateTestTriangle();
        
        // Act & Assert
        figure.Name = "First Name";
        Assert.That(figure.Name, Is.EqualTo("First Name"));
        
        figure.Name = "Second Name";
        Assert.That(figure.Name, Is.EqualTo("Second Name"));
        
        figure.Name = "Third Name";
        Assert.That(figure.Name, Is.EqualTo("Third Name"));
    }

    [Test]
    public void GetPointsCount_ReturnsCorrectNumberOfPoints()
    {
        // Arrange
        var triangle = new Figure(new Point(0, 0), new Point(1, 0), new Point(0, 1));
        var quadrilateral = new Figure(new Point(0, 0), new Point(0, 1), new Point(1, 1), new Point(1, 0));
        var pentagon = new Figure(new Point(0, 0), new Point(0, 1), new Point(1, 2), new Point(2, 1), new Point(2, 0));
        
        // Act & Assert
        Assert.That(triangle.GetPointsCount(), Is.EqualTo(3));
        Assert.That(quadrilateral.GetPointsCount(), Is.EqualTo(4));
        Assert.That(pentagon.GetPointsCount(), Is.EqualTo(5));
    }

    [Test]
    public void PerimeterCalculator_WithNegativeCoordinates_CalculatesCorrectly()
    {
        // Arrange
        Point p1 = new Point(-1, -1);
        Point p2 = new Point(-1, 2);
        Point p3 = new Point(3, -1);
        var triangle = new Figure(p1, p2, p3);
        
        // Act
        double perimeter = triangle.PerimeterCalculator();
        
        // Assert
        Assert.That(perimeter, Is.GreaterThan(0));
    }

    private Figure CreateTestTriangle()
    {
        return new Figure(
            new Point(0, 0), 
            new Point(0, 1), 
            new Point(1, 0)
        );
    }
}