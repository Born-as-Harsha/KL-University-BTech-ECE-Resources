using System;

class CustomArray<T>
{
    private T[] array;
    private int startIndex;

    // Constructor
    public CustomArray(int length, int startIndex)
    {
        array = new T[length];
        this.startIndex = startIndex;
    }

    // First index
    public int FirstIndex
    {
        get { return startIndex; }
    }

    // Last index
    public int LastIndex
    {
        get { return startIndex + array.Length - 1; }
    }

    // Length
    public int Length
    {
        get { return array.Length; }
    }

    // Indexer
    public T this[int index]
    {
        get
        {
            return array[index - startIndex];
        }
        set
        {
            array[index - startIndex] = value;
        }
    }

    // Convert to normal array
    public T[] ToArray()
    {
        return array;
    }
}

class Program
{
    static void Main()
    {
        // Create CustomArray of 5 integers
        CustomArray<int> numbers = new CustomArray<int>(5, 10);

        // Store values using custom indexes
        numbers[10] = 100;
        numbers[11] = 200;
        numbers[12] = 300;
        numbers[13] = 400;
        numbers[14] = 500;

        Console.WriteLine("First Index: " + numbers.FirstIndex);
        Console.WriteLine("Last Index: " + numbers.LastIndex);
        Console.WriteLine("Length: " + numbers.Length);

        Console.WriteLine("\nArray Values:");

        for (int i = numbers.FirstIndex; i <= numbers.LastIndex; i++)
        {
            Console.WriteLine("Index " + i + " = " + numbers[i]);
        }

        // Standard array
        int[] normalArray = numbers.ToArray();

        Console.WriteLine("\nStandard Array:");

        for (int i = 0; i < normalArray.Length; i++)
        {
            Console.WriteLine(normalArray[i]);
        }
    }
}