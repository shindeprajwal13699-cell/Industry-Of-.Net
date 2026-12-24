using System;
using Employee;

public class Sample{

    public static void Main(){

        EmployeeClass e1 = new EmployeeClass(101,"Prajwal");
        EmployeeClass e2 = new EmployeeClass(102,"Shubham");
        EmployeeClass e3 = new EmployeeClass(103,"rahul");

        EmployeeClass e4 = new EmployeeClass();
        e4[0]="plex project";
        e4[1]="ERP Project";
        e4[2]= "SAP Project";

        Console.WriteLine(e4[0]);
        Console.WriteLine(e4[1]);
        Console.WriteLine(e4[2]);

        Console.WriteLine(EmployeeClass.companyName);
        Console.WriteLine(EmployeeClass.EmpCount);
    }
}
