using System;
namespace Inheritance_Class_Libraries;


public class Product
{
  public int ProductId {get; set;}
  public string ProductName {get; set;}
  public double ProductPrice {get; set;}

  public Product(string extraString){
    Console.WriteLine("Implemented base class Constructor also adding derived constructor presence if present:"+extraString);
  }

  public virtual void DisplayProductInfo(){
    Console.WriteLine("Product Id :"+ProductId +"\n Product Name :"+ ProductName +"\n Product Price :"+ ProductPrice);
  }
}

public class ElectronicProduct: Product
{
    public double ElectronicTax {get; set;}

    public ElectronicProduct(): base("This base class constructor has been called from derived class constructor")
    {

    }

    public override void DisplayProductInfo(){
        base.DisplayProductInfo();
        Console.WriteLine("adding the Tax:"+ ElectronicTax);
    }
}
