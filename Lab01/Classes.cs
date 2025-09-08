namespace Lab01;

public class Rectangle
{
    double sideA;
    double sideB;

    public Rectangle(double sideA, double sideB)
    {
        if (sideA <= 0 || sideB <= 0)
            throw new ArgumentException("Стороны должны быть положительными числами");

        this.sideA = sideA;
        this.sideB = sideB;
    }

    private double CalculateArea()
    {
        return sideA * sideB;
    }

    private double CalculatePerimeter()
    {
        return (sideA + sideB) * 2;
    }

    public double Area
    {
        get { return CalculateArea(); }
    }

    public double Perimeter
    {
        get { return CalculatePerimeter(); }
    }
}

public class Point
{
    private readonly int x;
    private readonly int y;

    public Point(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public int X => x;
    public int Y => y;
}

public class Figure
{
    private readonly Point[] points;
    public string Name { get; set; }

    public Figure(Point point1, Point point2, Point point3)
        : this(point1, point2, point3, null, null)
    {
    }

    public Figure(Point point1, Point point2, Point point3, Point point4)
        : this(point1, point2, point3, point4, null)
    {
    }

    public Figure(Point point1, Point point2, Point point3, Point point4, Point point5)
    {
        if (point5 != null)
        {
            points = new[] { point1, point2, point3, point4, point5 };
            Name = "Пятиугольник";
        }
        else if (point4 != null)
        {
            points = new[] { point1, point2, point3, point4 };
            Name = "Четырёхугольник";
        }
        else
        {
            points = new[] { point1, point2, point3 };
            Name = "Треугольник";
        }
    }

    public double LengthSide(Point A, Point B)
    {
        int deltaX = B.X - A.X;
        int deltaY = B.Y - A.Y;
        return Math.Sqrt(deltaX * deltaX + deltaY * deltaY);
    }

    public double PerimeterCalculator()
    {
        if (points.Length < 3)
            return 0;

        double perimeter = 0;
        for (int i = 0; i < points.Length; i++)
        {
            Point current = points[i];
            Point next = points[(i + 1) % points.Length];
            perimeter += LengthSide(current, next);
        }

        return perimeter;
    }

    public int GetPointsCount() => points.Length;
}

