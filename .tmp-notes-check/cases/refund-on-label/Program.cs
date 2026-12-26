abstract class Payment { public void Audit() {} }
interface IRefund { void Refund(decimal amount); }
class CardPayment : Payment, IRefund { public void Refund(decimal amount) {} }
class App { static void Main() { Payment bill = new CardPayment(); bill.Refund(10m); } }
