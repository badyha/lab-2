using System;

class Triangle
{
    public (double x, double y) A { get; }
    public (double x, double y) B { get; }
    public (double x, double y) C { get; }

    public Triangle((double x, double y) a, (double x, double y) b, (double x, double y) c)
    {
        A = a;
        B = b;
        C = c;
    }

    // Метод для обчислення площі трикутника за формулою Герона
    public double Area()
    {
        double ab = Distance(A, B);
        double bc = Distance(B, C);
        double ca = Distance(C, A);
        double s = (ab + bc + ca) / 2;
        return Math.Sqrt(s * (s - ab) * (s - bc) * (s - ca));
    }

    private double Distance((double x, double y) p1, (double x, double y) p2)
    {
        return Math.Sqrt(Math.Pow(p2.x - p1.x, 2) + Math.Pow(p2.y - p1.y, 2));
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Введіть координати трьох вершин трикутника (через пробіл):");

        var a = ReadPoint("A");
        var b = ReadPoint("B");
        var c = ReadPoint("C");

        Triangle triangle = new Triangle(a, b, c);
        double area = triangle.Area();

        Console.WriteLine($"Площа трикутника: {area:F2}");
        Console.WriteLine("Натисніть Enter для завершення...");
        Console.ReadLine();
    }

    static (double x, double y) ReadPoint(string name)
    {
        while (true)
        {
            Console.Write($"Вершина {name} (x y): ");
            string input = Console.ReadLine();
            var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 2 &&
                double.TryParse(parts[0].Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double x) &&
                double.TryParse(parts[1].Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double y))
            {
                return (x, y);
            }
            Console.WriteLine("Некоректний ввід! Введіть дві координати через пробіл.");
        }
    }
}