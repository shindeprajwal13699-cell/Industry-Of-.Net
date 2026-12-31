using System;
using System.Collections.Generic;

interface IFileReader
{
    string Read(string name);
}

interface IFileStore: IFileReader
{
    void Upload(string name ,string content);
}

interface IAuditable
{
   string Describe();
}

interface IHealthCheck
{
  string Describe();
}

public abstract class Storage: IFileStore
{
    private readonly Dictionary<string,string> _file = new();
    protected abstract string Location{get;}
    public void Upload(string name, string content){
         ArgumentException.ThrowIfNullOrWhiteSpace(name);
         _file[name] = content;
         Console.WriteLine($"Saved file {name} to {Location}");
    }
    public string Read(string name)=> _file[name];
}

public abstract class CloudStorage(string region):Storage
{
   protected abstract string provider{get;}

   protected override string Location => $"{provider} and ({region})";
}

public class LocalStorage : Storage
{
    protected override string Location => "local disk";
}

class S3Storage() : CloudStorage("ap-south-1"), IAuditable, IHealthCheck
{
    protected override string provider => "Amazon S3";

    string IAuditable.Describe() => "Audit: uploads are tracked";
    string IHealthCheck.Describe() => "Health: OK";
}


public class program{
    public static void Main(){
        IFileStore[] stores = [new LocalStorage(), new S3Storage()];
        
        foreach (IFileStore store in stores)          // dynamic polymorphism
        {
            store.Upload("report.txt", "Sales data");
            Console.WriteLine(store.Read("report.txt"));
        }
        
        var s3 = new S3Storage();
        Console.WriteLine(((IAuditable)s3).Describe());      // explicit interfaces calls.
        Console.WriteLine(((IHealthCheck)s3).Describe());

    }
}