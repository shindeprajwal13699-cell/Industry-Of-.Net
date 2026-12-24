 using System;
 using ProductClassLibrary;
 
 class Sample{
    

    public static void Main(){
        Product product1 = new Product();
        Product product2 = new Product();
        
        // string prodname1 = "Mobile Phone";

        product1.SetProductName("mobile phone","laptop","Cords");
        product1.SetCost(35000);

        // product2.SetProductName("Laptop");
        product2.SetCost(57000.67);

        // Console.WriteLine("product is:"+prodname1);
        // Console.WriteLine("product is:"+prodname1+" and cost is: "+product1.GetCost());
        Console.WriteLine("product is:"+product2.GetProductName()+" and cost is: "+product2.GetCost());

        Console.WriteLine("Total cost of "+ product1.GetProductName()+" and "+product2.GetProductName()+" is: "+product1.TotalPurchasing(product1,product2));

    }
}
