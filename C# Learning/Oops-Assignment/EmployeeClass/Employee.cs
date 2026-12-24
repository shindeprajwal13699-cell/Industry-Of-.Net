namespace EmployeeClass;

public class Employee
{
    public int EmpID;

    public string EmpName;

    public double SalaryPerHour;

    public double NoOfWorkingHours;

    public double NetSalary;

    public static string OrganisationName;

    public const string TypeOfEmployee = "Contract Based";

    public readonly string DepartmentName;

    public Employee(){
        DepartmentName = "Finance Department";
    }

    public double CalculateNetSalary(double SalaryPerHour, int NoOfWorkingHours){
        NetSalary = SalaryPerHour * NoOfWorkingHours;
        return NetSalary;
    }

}
