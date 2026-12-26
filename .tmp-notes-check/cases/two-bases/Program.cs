abstract class Payment { public abstract void Pay(decimal amount); }
class AnotherBase { }
class CardPayment : Payment, AnotherBase { public override void Pay(decimal amount) {} }
