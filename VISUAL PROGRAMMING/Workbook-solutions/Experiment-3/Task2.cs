using System;

class ArrayRectangles
{
    private Rectangle[] rectangle_array;

    // Constructor with size
    public ArrayRectangles(int n)
    {
        rectangle_array = new Rectangle[n];
    }

    // Constructor with rectangles
    public ArrayRectangles(params Rectangle[] rectangles)
    {
        rectangle_array = rectangles;
    }

    // Add rectangle to nearest free place
    public bool AddRectangle(Rectangle rectangle)
    {
        for (int i = 0; i < rectangle_array.Length; i++)
        {
            if (rectangle_array[i] == null)
            {
                rectangle_array[i] = rectangle;
                return true;
            }
        }

        return false;
    }

    // Index of rectangle with maximum area
    public int NumberMaxArea()
    {
        int index = -1;
        double maxArea = 0;

        for (int i = 0; i < rectangle_array.Length; i++)
        {
            if (rectangle_array[i] != null)
            {
                if (rectangle_array[i].Area() > maxArea)
                {
                    maxArea = rectangle_array[i].Area();
                    index = i;
                }
            }
        }

        return index;
    }

    // Index of rectangle with minimum perimeter
    public int NumberMinPerimeter()
    {
        int index = -1;
        double minPerimeter = double.MaxValue;

        for (int i = 0; i < rectangle_array.Length; i++)
        {
            if (rectangle_array[i] != null)
            {
                if (rectangle_array[i].Perimeter() < minPerimeter)
                {
                    minPerimeter = rectangle_array[i].Perimeter();
                    index = i;
                }
            }
        }

        return index;
    }

    // Number of squares
    public int NumberSquare()
    {
        int count = 0;

        for (int i = 0; i < rectangle_array.Length; i++)
        {
            if (rectangle_array[i] != null &&
                rectangle_array[i].IsSquare())
            {
                count++;
            }
        }

        return count;
    }
}

class Program
{
    static void Main()
    {
        Rectangle r1 = new Rectangle(5, 5);
        Rectangle r2 = new Rectangle(4, 3);
        Rectangle r3 = new Rectangle(6, 2);

        ArrayRectangles arr = new ArrayRectangles(5);

        arr.AddRectangle(r1);
        arr.AddRectangle(r2);
        arr.AddRectangle(r3);

        Console.WriteLine(
            "Maximum Area Index: " +
            arr.NumberMaxArea());

        Console.WriteLine(
            "Minimum Perimeter Index: " +
            arr.NumberMinPerimeter());

        Console.WriteLine(
            "Number of Squares: " +
            arr.NumberSquare());
    }
}