class Point
{
    private double x;
    private double y;
    private string name;
    public Point(double x, double y, string name)
    {
        this.x = x;
        this.y = y;
        this.name = name;
    }
    public double X
    {
        get { return x; }
    }
    public double Y
    {
        get { return y; }
    }
    public string Name
    {
        get { return name; }
    }
}
class Figure
{
    private Point[] points;
    private string name;
    public Figure(Point A, Point B, Point C)
    {
        points = new Point[] { A, B, C };
        name = "трикутник";
    }
    public Figure(Point A, Point B, Point C, Point D)
    {
        points = new Point[] { A, B, C, D };
        name = "чотирикутник";
    }
    public Figure(Point A, Point B, Point C, Point D, Point E)
    {
        points = new Point[] { A, B, C, D, E };
        name = "пятикутник";
    }
    public double GetSideLength(Point A, Point B)
    {
        return Math.Sqrt(
            Math.Pow(B.X - A.X, 2) +
            Math.Pow(B.Y - A.Y, 2)
        );
    }
    public void CalculatePerimeter()
    {
        double perimeter = 0;

        for (int i = 0; i < points.Length; i++)
        {
            Point current = points[i];
            Point next = points[(i + 1) % points.Length];

            perimeter += GetSideLength(current, next);
        }

        Console.WriteLine($"фігура: {name}");
        Console.WriteLine($"периметр: {perimeter}");
    }
}
class Program
{
    static void Main()
    {
        Point A = new Point(0, 0, "A");
        Point B = new Point(0, 3, "B");
        Point C = new Point(4, 0, "C");

        Figure triangle = new Figure(A, B, C);
        triangle.CalculatePerimeter();
    }
}