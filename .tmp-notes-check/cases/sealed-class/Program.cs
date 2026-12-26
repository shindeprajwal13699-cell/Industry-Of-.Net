abstract class Payment { protected Payment(string c) {} public abstract void Pay(decimal amount); }
sealed class WalletPayment : Payment {
  public WalletPayment(string customer) : base(customer) {}
  public override void Pay(decimal amount) {}
}
class GoldWallet : WalletPayment { public GoldWallet(string customer) : base(customer) {} }
