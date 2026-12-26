abstract class Payment { protected Payment(string c) {} public abstract void Pay(decimal amount); }
interface IRefund { void Refund(decimal amount); }
interface IReceiptPrinter { }
class CardPayment : Payment, IRefund, IReceiptPrinter {
  public CardPayment(string c) : base(c) {}
  public override void Pay(decimal amount) {}
  public void Refund(decimal amount) {}
}
