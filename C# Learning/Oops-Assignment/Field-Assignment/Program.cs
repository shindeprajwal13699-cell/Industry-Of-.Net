using System;
using EmployeeClass;
class Sample{

    public static void Main(){

        Employee employeeClass = new Employee();
        Console.WriteLine("Net Salary for 15 hr is "+ employeeClass.CalculateNetSalary(100.45, 15)+" RS");
    }
}
