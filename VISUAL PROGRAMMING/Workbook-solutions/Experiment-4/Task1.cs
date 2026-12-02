using System;

// Employee class
class Employee
{
    private string name;
    private double salary;
    private double bonus;

    public string Name
    {
        get { return name; }
    }

    public double Salary
    {
        get { return salary; }
        set { salary = value; }
    }

    public Employee(string name, double salary)
    {
        this.name = name;
        this.salary = salary;
        this.bonus = 0;
    }

    public virtual void SetBonus(double bonus)
    {
        this.bonus = bonus;
    }

    public double ToPay()
    {
        return salary + bonus;
    }
}

// SalesPerson class
class SalesPerson : Employee
{
    private int percent;

    public SalesPerson(string name, double salary, int percent)
        : base(name, salary)
    {
        this.percent = percent;
    }

    public override void SetBonus(double bonus)
    {
        if (percent > 200)
            base.SetBonus(bonus * 3);
        else if (percent > 100)
            base.SetBonus(bonus * 2);
        else
            base.SetBonus(bonus);
    }
}

// Manager class
class Manager : Employee
{
    private int quantity;

    public Manager(string name, double salary, int clientAmount)
        : base(name, salary)
    {
        quantity = clientAmount;
    }

    public override void SetBonus(double bonus)
    {
        if (quantity > 150)
            base.SetBonus(bonus + 1000);
        else if (quantity > 100)
            base.SetBonus(bonus + 500);
        else
            base.SetBonus(bonus);
    }
}