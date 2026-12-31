using System;
using PaymentClassLibrary;

public class sample
{
    public static void Main(){
        // We used abstract class label with the abstract class implement derived class object
        Payment p = new Payment("Ravi");
        p.payee();

        // CardPayment cardPayment=  new CardPayment("Pratik");
        // cardPayment.payee();
    }
}