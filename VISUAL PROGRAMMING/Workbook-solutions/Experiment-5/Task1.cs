using System;

abstract class Deposit
{
    public double Money { get; }
    public int Period { get; }

    public Deposit(double depositAmount, int depositPeriod)
    {
        Money = depositAmount;
        Period = depositPeriod;
    }

    public abstract double Income();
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
class SpecialDeposit : Deposit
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
            amount = Math.Round(amount + (amount * i / 100), 2);
        }

        return Math.Round(amount - Money, 2);
    }
}

// Long-term Deposit
class LongDeposit : Deposit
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
}

// Client
class Client
{
    private Deposit[] deposits;

    public Client()
    {
        deposits = new Deposit[10];
    }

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

    public double MaxIncome()
    {
        double max = 0;

        for (int i = 0; i < deposits.Length; i++)
        {
            if (deposits[i] != null)
            {
                double income = deposits[i].Income();

                if (income > max)
                    max = income;
            }
        }
        return Math.Round(max, 2);
    }

    public double GetIncomeByNumber(int number)
    {
        if (number < 1 || number > 10)
            return 0;
        if (deposits[number - 1] == null)
            return 0;
        return deposits[number - 1].Income();
    }
}

// Main Program
class Program
{
    static void Main()
    {
        Client client = new Client();
        client.AddDeposit(new BaseDeposit(1000, 3));
        client.AddDeposit(new SpecialDeposit(1000, 2));
        client.AddDeposit(new LongDeposit(1000, 8));
        Console.WriteLine("Income of Deposit 1: " + client.GetIncomeByNumber(1));
        Console.WriteLine("Income of Deposit 2: " +client.GetIncomeByNumber(2));
        Console.WriteLine("Income of Deposit 3: " +client.GetIncomeByNumber(3));
        Console.WriteLine("Total Income: " +client.TotalIncome());
        Console.WriteLine("Maximum Income: " +client.MaxIncome());
    }
}