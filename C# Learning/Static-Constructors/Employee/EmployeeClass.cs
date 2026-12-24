namespace Employee;

public class EmployeeClass
{

    public int EmpId {get; set;}
    public string EmpName{get; set;}

    private string []EmpProjects = new string[3];

    //
    public string this[int index]{

        get => EmpProjects[index];
        set => EmpProjects[index]= value;
    }
    

    // Static memebers
    public static string companyName{get; private set;}
    public static int EmpCount{get; private set;}

// static consturctor to initialize the static memebers
    static EmployeeClass(){
        System.Console.WriteLine("static consturctor initialized");
        companyName ="infor";
        EmpCount = 0;
    }

//instance consturctor to increase the static empcount and set the instance varibles  

    public EmployeeClass(int id, string name){
        System.Console.WriteLine("Instance Constructor initalized");
        this.EmpId = id;
        this.EmpName = name;
        EmpCount++;
    }

    public EmployeeClass(){
        System.Console.WriteLine("Instance Parameter Less constructor is invoked");
    }

}
