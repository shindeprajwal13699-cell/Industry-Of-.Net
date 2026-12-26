using System.Globalization;

Console.WriteLine("== S3 ==");
S3.Product item = new S3.ElectronicProduct { Name = "Mobile", Tax = 18 };
item.Display();

Console.WriteLine("== S4 new ==");
S4.Product p = new S4.Electronic();
S4.Electronic e = new S4.Electronic();
p.Pay();
e.Pay();

Console.WriteLine("== S4 override ==");
S4b.Product p2 = new S4b.Electronic();
S4b.Electronic e2 = new S4b.Electronic();
p2.Pay();
e2.Pay();

Console.WriteLine("== S5 simple ==");
_ = new S5.Electronic();

Console.WriteLine("== S5 trap1 ==");
_ = new S5b.Electronic();

Console.WriteLine("== S5 trap2 ==");
_ = new S5c.Electronic();

Console.WriteLine("== S8 success ==");
S8.Payment bill = new S8.CardPayment("Asha");
bill.Audit();
if (bill is S8.IRefund refundable) refundable.Refund(10m);
S8.IRefund? maybe = bill as S8.IRefund;
if (maybe is not null) maybe.Refund(10m);
((S8.IRefund)bill).Refund(10m);

Console.WriteLine("== S8 as wrong ==");
S8.Payment wallet = new S8.WalletPayment("Asha");
Console.WriteLine((wallet as S8.IRefund) is null ? "as-null" : "as-hit");
Console.WriteLine(wallet is S8.IRefund ? "is-true" : "is-false");
try { ((S8.IRefund)wallet).Refund(10m); }
catch (InvalidCastException) { Console.WriteLine("cast-threw"); }
try { S8.IRefund? n = (S8.IRefund)(S8.Payment)null!; Console.WriteLine(n is null ? "null-cast-stays-null" : "null-cast-threw"); }
catch (Exception ex) { Console.WriteLine("null-cast-" + ex.GetType().Name); }

Console.WriteLine("== S9 ==");
try { S9.Shop.Checkout(new S9.SurprisePay("Asha"), 50m); }
catch (InvalidOperationException ex) { Console.WriteLine("threw " + ex.Message); }

Console.WriteLine("== S10 ==");
S10.Payment a = new S10.CardPayment("Asha", new S10.PercentFee(2));
S10.Payment b = new S10.CardPayment("Asha", new S10.FlatFee(10));
a.Pay(100m);
b.Pay(100m);

Console.WriteLine("== S11 ==");
new S11.UpiPayment("Asha").Process(100m);
try { new S11.UpiPayment("Asha").Process(0m); }
catch (ArgumentOutOfRangeException) { Console.WriteLine("zero-rejected"); }

namespace S3
{
    public class Product
    {
        public string Name { get; set; } = "";
        public virtual void Display() => Console.WriteLine($"Product: {Name}");
    }
    public class ElectronicProduct : Product
    {
        public double Tax { get; set; }
        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Tax: {Tax}");
        }
    }
}
namespace S4
{
    public class Product { public virtual void Pay() => Console.WriteLine("Product"); }
    public class Electronic : Product { public new void Pay() => Console.WriteLine("Electronic"); }
}
namespace S4b
{
    public class Product { public virtual void Pay() => Console.WriteLine("Product"); }
    public class Electronic : Product { public override void Pay() => Console.WriteLine("Electronic"); }
}
namespace S5
{
    public class Product { public Product() => Console.WriteLine("3. parent body"); }
    public class Electronic : Product
    {
        private readonly string channel = "UPI";
        public Electronic() => Console.WriteLine($"4. child body, channel = {channel}");
    }
}
namespace S5b
{
    public class Product
    {
        public Product() => Pay();
        public virtual void Pay() => Console.WriteLine("Product pay");
    }
    public class Electronic : Product
    {
        private readonly string channel = "UPI";
        public Electronic() => Console.WriteLine("child body");
        public override void Pay() => Console.WriteLine($"channel = [{channel}]");
    }
}
namespace S5c
{
    public class Product
    {
        public Product() => Pay();
        public virtual void Pay() => Console.WriteLine("Product pay");
    }
    public class Electronic : Product
    {
        private readonly string setBesideField = "UPI";
        private string? setInBody;
        public Electronic()
        {
            setInBody = "UPI";
            Console.WriteLine("child body");
        }
        public override void Pay() =>
            Console.WriteLine($"beside field = [{setBesideField}], in body = [{setInBody}]");
    }
}
namespace S8
{
    public abstract class Payment
    {
        public string Customer { get; }
        protected Payment(string customer) => Customer = customer;
        public abstract void Pay(decimal amount);
        public void Audit() => Console.WriteLine($"audit {Customer}");
    }
    public interface IRefund { void Refund(decimal amount); }
    public class CardPayment : Payment, IRefund
    {
        public CardPayment(string customer) : base(customer) { }
        public override void Pay(decimal amount) => Console.WriteLine($"card {amount}");
        public void Refund(decimal amount) => Console.WriteLine($"refund {amount}");
    }
    public class WalletPayment : Payment
    {
        public WalletPayment(string customer) : base(customer) { }
        public override void Pay(decimal amount) => Console.WriteLine($"wallet {amount}");
    }
}
namespace S9
{
    public abstract class Payment
    {
        public string Customer { get; }
        protected Payment(string customer) => Customer = customer;
        public abstract void Pay(decimal amount);
    }
    public class SurprisePay : Payment
    {
        public SurprisePay(string customer) : base(customer) { }
        public override void Pay(decimal amount)
        {
            if (amount < 1000) throw new InvalidOperationException("too small");
            Console.WriteLine(amount);
        }
    }
    public static class Shop
    {
        public static void Checkout(Payment bill, decimal amount) => bill.Pay(amount);
    }
}
namespace S10
{
    public abstract class Payment
    {
        protected Payment(string customer) { }
        public abstract void Pay(decimal amount);
    }
    public interface IFeeRule { decimal FeeFor(decimal amount); }
    public sealed class PercentFee : IFeeRule
    {
        private readonly decimal percent;
        public PercentFee(decimal percent) => this.percent = percent;
        public decimal FeeFor(decimal amount) => amount * percent / 100m;
    }
    public sealed class FlatFee : IFeeRule
    {
        private readonly decimal fee;
        public FlatFee(decimal fee) => this.fee = fee;
        public decimal FeeFor(decimal amount) => fee;
    }
    public class CardPayment : Payment
    {
        private readonly IFeeRule fees;
        public CardPayment(string customer, IFeeRule fees) : base(customer) => this.fees = fees;
        public override void Pay(decimal amount)
        {
            decimal fee = fees.FeeFor(amount);
            Console.WriteLine($"card debit {amount + fee}");
        }
    }
}
namespace S11
{
    public abstract class Payment
    {
        public string Customer { get; }
        protected Payment(string customer) => Customer = customer;
        public void Process(decimal amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Collect(amount);
            Console.WriteLine($"receipt for {Customer}: {amount}");
        }
        protected abstract void Collect(decimal amount);
    }
    public sealed class UpiPayment : Payment
    {
        public UpiPayment(string customer) : base(customer) { }
        protected override void Collect(decimal amount) => Console.WriteLine($"UPI collect {amount}");
    }
}
