using System;

namespace PaymentClassLibrary;

public abstract class Payment
{
  public string customer {get;}
  public Payment(string customer)=> this.customer = customer;
  public void pay()=> Console.WriteLine("We are doing abstract class payment");
  public abstract void payee();
}

public interface IRefundable{
  void refund(decimal amount);
}

public class CardPayment : Payment,IRefundable
{
  public CardPayment(string customer):base(customer){}
  
  public override void payee(){
    Console.WriteLine($"{customer} is going to pay");
  }
  public void refund(decimal amount){
    Console.WriteLine($"{amount} is needs to pay");
  }
}
