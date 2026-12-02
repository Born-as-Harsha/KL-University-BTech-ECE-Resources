using System;

class Rectangle
{
    private double sideA;
    private double sideB;

    // Constructor with two parameters
    public Rectangle(double a, double b)
    {
        sideA = a;
        sideB = b;
    }

    // Constructor with one parameter
    public Rectangle(double a)
    {
        sideA = a;
        sideB = 5;
    }

    // Default constructor
    public Rectangle()
    {
        sideA = 4;
        sideB = 3;
    }

    // Get Side A
    public double GetSideA()
    {
        return sideA;
    }

    // Get Side B
    public double GetSideB()
    {
        return sideB;
    }

    // Calculate Area
    public double Area()
    {
        return sideA * sideB;
    }

    // Calculate Perimeter
    public double Perimeter()
    {
        return 2 * (sideA + sideB);
    }

    // Check whether rectangle is square
    public bool IsSquare()
    {
        return sideA == sideB;
    }

    // Swap sides
    public void ReplaceSides()
    {
        double temp = sideA;
        sideA = sideB;
        sideB = temp;
    }
}
class Program
{
    static void Main()
    {
        Rectangle r = new Rectangle(5, 5);

        Console.WriteLine("Side A: " + r.GetSideA());
        Console.WriteLine("Side B: " + r.GetSideB());
        Console.WriteLine("Area: " + r.Area());
        Console.WriteLine("Perimeter: " + r.Perimeter());
        Console.WriteLine("Is Square: " + r.IsSquare());

        r.ReplaceSides();

        Console.WriteLine("After replacing sides:");
        Console.WriteLine("Side A: " + r.GetSideA());
        Console.WriteLine("Side B: " + r.GetSideB());
    }
}