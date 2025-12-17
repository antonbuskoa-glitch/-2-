class Rectangle
{
    private double side1;
    private double side2;
    public Rectangle(double side1, double side2)
    {
        this.side1 = side1;
        this.side2 = side2;
    }
    public double CalculateArea()
    {
        return side1 * side2;
    }
    public double CalculatePerimeter()
    {
        return 2 * (side1 + side2);
    }
    public double area
    {
        get { return CalculateArea(); }
    }
    public double perimeter
    {
        get { return CalculatePerimeter(); }
    }
}
class zadacha
{
    static void Main()
    {
        Console.Write("введіть довжину першої сторони: ");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.Write("введіть довжину другої сторони: ");
        double b = Convert.ToDouble(Console.ReadLine());

        Rectangle rectangle = new Rectangle(a, b);

        Console.WriteLine($"площа прямокутника: {rectangle.area}");
        Console.WriteLine($"периметр прямокутника: {rectangle.perimeter}");
    }
}