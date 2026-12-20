using System.Threading;

namespace AirportSimulator.Core;

public enum EmployeeRole
{
    Security,
    CheckIn,
}

public abstract class Employee
{
    private static int lastEmployeeNumber;

    public string Name { get; protected set; }
    public decimal Salary { get; protected set; }
    public string EmployeeId { get; }

    protected Employee()
    {
        EmployeeId = "AW" + Interlocked.Increment(ref lastEmployeeNumber);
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
