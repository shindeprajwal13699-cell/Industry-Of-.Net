using System;
namespace ProductClassLibrary;

public class Product
{ 
    private string productName = default;
    private double Cost;
    

    public void SetProductName(params string[]productName){
        // productName = "IPhone Pro Max";
        for(int i=0;i<productName.Length;i++){
            Console.WriteLine("product name"+productName[i]);
        }
    }

    public void SetCost(double cost){
        this.Cost = cost;
    }

    public string GetProductName(){
        return productName;
    }

    public double GetCost(){
        return Cost;
    }

    public double TotalPurchasing(Product product1,Product product2){
        double total = TotalPurchase(product1.GetCost(),product2.GetCost());
        static double TotalPurchase(double c1,double c2){
        double total;
        return total = c1 + c2;
        }
        return total;
    }


}
