class Company
{
    private Employee[] employees;

    public Company(Employee[] employees)
    {
        this.employees = employees;
    }

    public void GiveEverybodyBonus(double companyBonus)
    {
        foreach (Employee employee in employees)
        {
            employee.SetBonus(companyBonus);
        }
    }

    public double TotalToPay()
    {
        double total = 0;

        foreach (Employee employee in employees)
        {
            total += employee.ToPay();
        }

        return total;
    }

    public string NameMaxSalary()
    {
        Employee maxEmployee = employees[0];

        foreach (Employee employee in employees)
        {
            if (employee.ToPay() > maxEmployee.ToPay())
            {
                maxEmployee = employee;
            }
        }

        return maxEmployee.Name;
    }
}