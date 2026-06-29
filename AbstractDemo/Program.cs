enum EmployeeType
{
    Manager,
    Developer,
    Designer,
}
//struct Employee
struct Employee
{
    public int Id;//fields Unique identifier for the employee
    public string Name;
}
//interface
interface IPayment
{
    public void Pay();
}
//abstract(RTP) class
abstract class Person
{
    public abstract void Work();
}

class Developer : Person, IPayment
{
    public void Pay()
    {
        Console.WriteLine("Salary paid Rs. 50k.");
    }
    public override void Work()
    {
        Console.WriteLine("Developer is writing code.");
    }

}

//sealed class
public sealed class Company
{
    public void Show()
    {
        Console.WriteLine("This is sealed class.");
    }
}
class Program
{
    public static void Main()
    {
        Employee employee;
        employee.Id = 101;
        employee.Name = "Aakriti";

        Console.WriteLine($"Employee ID: {employee.Id}, Name: {employee.Name}");

        //enum
        EmployeeType employeeType = EmployeeType.Developer;
        Console.WriteLine("Employee Type:" + employeeType);

        //abstrac+interface
        Developer dev = new Developer();
        dev.Work();
        dev.Pay();

        //sealed class
        Company company = new Company();
        company.Show();
        Console.WriteLine("Program has been terminated.");
    }
}
