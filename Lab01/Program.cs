using Lab01;

class Program
{
    static void Main()
    {
        Console.WriteLine("Минимальные и максимальные значения типов данных CTS");
        Console.WriteLine("===================================================");
        Console.WriteLine();

        // Целочисленные знаковые типы
        Console.WriteLine($"sbyte:  {sbyte.MinValue} до {sbyte.MaxValue}");
        Console.WriteLine($"short:  {short.MinValue} до {short.MaxValue}");
        Console.WriteLine($"int:    {int.MinValue} до {int.MaxValue}");
        Console.WriteLine($"long:   {long.MinValue} до {long.MaxValue}");
        Console.WriteLine();

        // Целочисленные беззнаковые типы
        Console.WriteLine($"byte:   {byte.MinValue} до {byte.MaxValue}");
        Console.WriteLine($"ushort: {ushort.MinValue} до {ushort.MaxValue}");
        Console.WriteLine($"uint:   {uint.MinValue} до {uint.MaxValue}");
        Console.WriteLine($"ulong:  {ulong.MinValue} до {ulong.MaxValue}");
        Console.WriteLine();

        // Типы с плавающей запятой
        Console.WriteLine($"float:  {float.MinValue} до {float.MaxValue}");
        Console.WriteLine($"double: {double.MinValue} до {double.MaxValue}");
        Console.WriteLine();

        // Десятичный тип
        Console.WriteLine($"decimal: {decimal.MinValue} до {decimal.MaxValue}");
        Console.WriteLine();

        // Символьный тип
        Console.WriteLine($"char:   {(int)char.MinValue} до {(int)char.MaxValue} (как коды Unicode)");
        Console.WriteLine();

        // Логический тип
        Console.WriteLine($"bool:   {bool.FalseString} до {bool.TrueString}");
        Console.WriteLine();

        // Размерные типы (зависят от платформы)
        Console.WriteLine($"nint:   Зависит от платформы ({(IntPtr.Size == 8 ? "64-bit" : "32-bit")})");
        Console.WriteLine($"nuint:  Зависит от платформы ({(UIntPtr.Size == 8 ? "64-bit" : "32-bit")})");

        // Вводим данные от пользователя
        double sideA = Convert.ToDouble(Console.ReadLine());
        double sideB = Convert.ToDouble(Console.ReadLine());

        // Создаём прямоугольник
        Console.ReadLine();
        Rectangle rect = new Rectangle(sideA, sideB);



        // Создаем треугольник
        Point p1 = new Point(0, 0);
        Point p2 = new Point(0, 3);
        Point p3 = new Point(4, 0);

        Figure triangle = new Figure(p1, p2, p3);
        Console.WriteLine($"Фигура: {triangle.Name}");
        Console.WriteLine($"Периметр: {triangle.PerimeterCalculator():F2}");
        Console.WriteLine();

        // Создаем четырехугольник
        Point p4 = new Point(0, 0);
        Point p5 = new Point(0, 4);
        Point p6 = new Point(3, 4);
        Point p7 = new Point(3, 0);

        Figure quadrilateral = new Figure(p4, p5, p6, p7);
        Console.WriteLine($"Фигура: {quadrilateral.Name}");
        Console.WriteLine($"Периметр: {quadrilateral.PerimeterCalculator():F2}");
        Console.WriteLine();

        // Создаем пятиугольник
        Point p8 = new Point(0, 0);
        Point p9 = new Point(0, 5);
        Point p10 = new Point(3, 5);
        Point p11 = new Point(4, 2);
        Point p12 = new Point(3, 0);

        Figure pentagon = new Figure(p8, p9, p10, p11, p12);
        Console.WriteLine($"Фигура: {pentagon.Name}");
        Console.WriteLine($"Периметр: {pentagon.PerimeterCalculator():F2}");

        // Демонстрация изменения названия
        pentagon.Name = "Кастомный пятиугольник";
        Console.WriteLine($"Переименовано: {pentagon.Name}");
    }
}

