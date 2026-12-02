using System;
using System.Collections;
using System.Collections.Generic;

interface IProlongable
{
    bool CanToProlong();
}

abstract class Deposit : IComparable<Deposit>
{
    public double Money { get; }
    public int Period { get; }

    public Deposit(double depositAmount, int depositPeriod)
    {
        Money = depositAmount;
        Period = depositPeriod;
    }

    public abstract double Income();

    // Compare deposits by total amount after interest
    public int CompareTo(Deposit other)
    {
        double total1 = Money + Income();
        double total2 = other.Money + other.Income();

        return total1.CompareTo(total2);
    }
}

// Regular Deposit
class BaseDeposit : Deposit
{
    public BaseDeposit(double amount, int period)
        : base(amount, period)
    {
    }

    public override double Income()
    {
        double amount = Money;

        for (int i = 1; i <= Period; i++)
        {
            amount = Math.Round(amount * 1.05, 2);
        }

        return Math.Round(amount - Money, 2);
    }
}

// Special Deposit
class SpecialDeposit : Deposit, IProlongable
{
    public SpecialDeposit(double amount, int period)
        : base(amount, period)
    {
    }

    public override double Income()
    {
        double amount = Money;

        for (int i = 1; i <= Period; i++)
        {
            amount = Math.Round(amount + amount * i / 100, 2);
        }

        return Math.Round(amount - Money, 2);
    }

    public bool CanToProlong()
    {
        return Money > 1000;
    }
}

// Long Deposit
class LongDeposit : Deposit, IProlongable
{
    public LongDeposit(double amount, int period)
        : base(amount, period)
    {
    }

    public override double Income()
    {
        double amount = Money;

        for (int i = 7; i <= Period; i++)
        {
            amount = Math.Round(amount * 1.15, 2);
        }

        return Math.Round(amount - Money, 2);
    }

    public bool CanToProlong()
    {
        return Period <= 36;
    }
}

// Client
class Client : IEnumerable<Deposit>
{
    private Deposit[] deposits;

    public Client()
    {
        deposits = new Deposit[10];
    }

    // Add deposit
    public bool AddDeposit(Deposit deposit)
    {
        for (int i = 0; i < deposits.Length; i++)
        {
            if (deposits[i] == null)
            {
                deposits[i] = deposit;
                return true;
            }
        }

        return false;
    }

    // Total income
    public double TotalIncome()
    {
        double total = 0;

        for (int i = 0; i < deposits.Length; i++)
        {
            if (deposits[i] != null)
            {
                total += deposits[i].Income();
            }
        }

        return Math.Round(total, 2);
    }

    // Maximum income
    public double MaxIncome()
    {
        double max = 0;

        for (int i = 0; i < deposits.Length; i++)
        {
            if (deposits[i] != null)
            {
                double income = deposits[i].Income();

                if (income > max)
                {
                    max = income;
                }
            }
        }

        return Math.Round(max, 2);
    }

    // Get income by deposit number
    public double GetIncomeByNumber(int number)
    {
        if (number < 1 || number > 10)
        {
            return 0;
        }

        if (deposits[number - 1] == null)
        {
            return 0;
        }

        return deposits[number - 1].Income();
    }

    // Sort deposits in descending order
    public void SortDeposits()
    {
        Array.Sort(deposits, CompareDeposits);
    }

    private int CompareDeposits(Deposit x, Deposit y)
    {
        if (x == null && y == null)
            return 0;

        if (x == null)
            return 1;

        if (y == null)
            return -1;

        return y.CompareTo(x);
    }

    // Count deposits that can be prolonged
    public int CountPossibleToProlongDeposit()
    {
        int count = 0;

        for (int i = 0; i < deposits.Length; i++)
        {
            if (deposits[i] is IProlongable)
            {
                IProlongable deposit =
                    (IProlongable)deposits[i];

                if (deposit.CanToProlong())
                {
                    count++;
                }
            }
        }

        return count;
    }

    // IEnumerable implementation
    public IEnumerator<Deposit> GetEnumerator()
    {
        for (int i = 0; i < deposits.Length; i++)
        {
            if (deposits[i] != null)
            {
                yield return deposits[i];
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

// Main
class Program
{
    static void Main()
    {
        Client client = new Client();

        client.AddDeposit(new BaseDeposit(1000, 3));
        client.AddDeposit(new SpecialDeposit(1500, 2));
        client.AddDeposit(new SpecialDeposit(800, 2));
        client.AddDeposit(new LongDeposit(2000, 24));
        client.AddDeposit(new LongDeposit(1000, 40));

        Console.WriteLine("Deposits:");

        foreach (Deposit d in client)
        {
            Console.WriteLine(
                d.GetType().Name +
                " | Amount: " + d.Money +
                " | Period: " + d.Period +
                " | Income: " + d.Income() +
                " | Total: " + (d.Money + d.Income())
            );
        }

        Console.WriteLine();

        Console.WriteLine("Total Income: " +
                          client.TotalIncome());

        Console.WriteLine("Maximum Income: " +
                          client.MaxIncome());

        Console.WriteLine("Possible to Prolong: " +
                          client.CountPossibleToProlongDeposit());

        Console.WriteLine();

        client.SortDeposits();

        Console.WriteLine("After Sorting:");

        foreach (Deposit d in client)
        {
            Console.WriteLine(
                d.GetType().Name +
                " | Total: " +
                Math.Round(d.Money + d.Income(), 2)
            );
        }
    }
}