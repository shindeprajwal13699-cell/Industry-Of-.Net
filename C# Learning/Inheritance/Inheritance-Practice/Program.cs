using System;
using Inheritance_Class_Libraries;

 class sample{

    public static void Main(){
// Scenario 1: Base class reference and base class object
        Product p1 = new Product("Directly Called to Product class not from derived");
        p1.ProductId = 101;
        p1.ProductName="Laptop";
        p1.ProductPrice=56000.34;

    // used base class the displayProductInfo() function from base class only 
        p1.DisplayProductInfo();

// Scenario 2: Base class reference and derived class object
        Product p2 = new ElectronicProduct();
        p2.ProductId=102;
        p2.ProductName="Mobile";
        p2.ProductPrice=67000.67;

    //used the overriden displayProductInfo() function from derived class as we have base class ref has been assigned with derived
    // class object and also base class function has been marked as virtual
        p2.DisplayProductInfo();

    //Method Hiding concept with New keyword : when there is Parent class reference variable assigned with child class object
    //then in that case parent class method is being called for whatever the method is being marked virtual parent class and new in child class with
    //same method name with same signature
         p2.print();

         ElectronicProduct p3 = new ElectronicProduct();
         

    }
}