abstract class Payment { protected Payment(string c) {} public abstract void Pay(decimal amount); }
class CardPayment : Payment {
  public CardPayment(string customer) : base(customer) {}
  public sealed override void Pay(decimal amount) {}
}
class GoldCard : CardPayment {
  public GoldCard(string customer) : base(customer) {}
  public override void Pay(decimal amount) {}
}
