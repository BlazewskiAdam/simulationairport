namespace AirportSimulator.Core;

public enum EmployeeRole
{
    Security,
    CheckIn,
}

public abstract class Employee
{
    private int counter = 1;

    public string Name { get; protected set; }
    public decimal Salary { get; protected set; }
    public string EmployeeId { get; }

    protected Employee()
    {
        EmployeeId = "AW" + counter;
        counter++;
    }
}

public class SecurityWorker : Employee
{
    private const decimal DefaultSalary = 3000;

    public SecurityWorker(string name)
    {
        Name = name;
        Salary = DefaultSalary;
    }
}

public class CheckInWorker : Employee
{
    private const decimal DefaultSalary = 3000;

    public CheckInWorker(string name)
    {
        Name = name;
        Salary = DefaultSalary;
    }
}

public class Pilot : Employee
{
    private const decimal DefaultSalary = 4500;

    public Pilot(string name)
    {
        Name = name;
        Salary = DefaultSalary;
    }
}
