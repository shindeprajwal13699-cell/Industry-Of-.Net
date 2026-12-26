# C# Inheritance — Interview Notes (SDE-1 / SDE-2)

These notes start from your `Product` / `ElectronicProduct` code and go through every idea the interview path was going to cover. Read them in order. Each section is one idea, one picture, one small program, and one thing interviewers use as a trap.

Try the snippets in `Inheritance-Practice/Program.cs`. In that file, put the lines that create and call objects **above** the class declarations (otherwise error CS8803). Some snippets are only fragments, or contain lines that are meant not to compile. The assignment at the end has no solution. Try it only after the notes.

---

## 1. What inheritance actually is

A derived class is a more specific version of a base class. It keeps the base data and actions, then adds its own.

Your code already does this. `ElectronicProduct` **is a** `Product`, plus a tax field and its own way of printing.

```mermaid
classDiagram
    class Product {
        +ProductId
        +ProductName
        +ProductPrice
        +DisplayProductInfo()
    }
    class ElectronicProduct {
        +ElectronicTax
        +DisplayProductInfo()
    }
    Product <|-- ElectronicProduct
```

Say it as a sentence before you inherit: "**An electronic product is a product.**" If that sentence sounds wrong, inheritance is the wrong tool. Section 10 comes back to this.

### What the child can see

| Member on the parent | Child can use it? | Outside code can use it? |
| --- | --- | --- |
| `public` | Yes | Yes |
| `protected` | Yes | No |
| `private` | No | No |

`private` still exists inside the object. The child simply cannot refer to it by name. Shared setup that a child must touch should be `protected`, or it should go through a method.

A class has **one** parent class. If you write no parent, the parent is `object`. A class may also sign many interfaces (section 6).

---

## 2. The label and the real object

This line has two types on it:

```csharp
Product p = new ElectronicProduct();
```

```text
Product p  =  new ElectronicProduct()
   |                    |
   |                    +-- the real object that was built
   +-- the label the variable is allowed to show
```

The label decides which members you are allowed to type (`ProductId`, `DisplayProductInfo`). The real object decides which **replaceable** method body runs.

That is the whole of "compile-time binding" and "runtime binding", in plain words:

- **Label choice.** The compiler looks at the type written on the variable. `p.ElectronicTax` does not compile, because the label `Product` has no tax field.
- **Object choice.** If the method was marked replaceable (`virtual`) and the child replaced it (`override`), the running program looks at the real object and runs the child body.

Your scenario 2 already does the object choice correctly for `override`. The next sections show when the label wins instead.

---

## 3. `virtual`, `override`, and `base`

Think of `DisplayProductInfo` as a form. `virtual` means "a child may reprint this page." `override` means "here is the new page." `base.DisplayProductInfo()` means "also fill in the parent's page."

```csharp
public class Product
{
    public string Name { get; set; } = "";

    public virtual void Display()
    {
        Console.WriteLine($"Product: {Name}");
    }
}

public class ElectronicProduct : Product
{
    public double Tax { get; set; }

    public override void Display()
    {
        base.Display();                          // parent's page first
        Console.WriteLine($"Tax: {Tax}");        // then the extra line
    }
}
```

```csharp
Product item = new ElectronicProduct { Name = "Mobile", Tax = 18 };
item.Display();
```

```text
Product: Mobile
Tax: 18
```

The variable is labelled `Product`. The real object is an `ElectronicProduct`, and `Display` was replaced, so the child page runs. `base` is how the child reuses the parent without copying it.

`override` is allowed only when the parent method is `virtual`, `abstract`, or already `override`. The names and parameters must match.

**Trap.** Forgetting `virtual` on the parent. With `override` in the child, the code does not compile (error CS0506). If you also leave out `override`, it compiles with warning CS0108: the child method is then a different method that happens to share a name (section 4), and a `Product` label will keep printing the parent text. Interviewers also watch whether you call `base` on purpose or copy the parent body.

---

## 4. `new` — same name, a second method

`new` does **not** replace the parent method. It hides the name and creates a second method.

```text
override                         new
+---------------------------+    +---------------------------+
| one slot named Display    |    | slot Display  -> parent   |
| the child body sits in it |    | another method Display    |
| any label finds that slot |    | only a child label sees it|
+---------------------------+    +---------------------------+
```

```csharp
public class Product
{
    public virtual void Pay() => Console.WriteLine("Product");
}

public class Electronic : Product
{
    public new void Pay() => Console.WriteLine("Electronic");
}

Product p = new Electronic();
Electronic e = new Electronic();
p.Pay();   // label is Product      -> Product
e.Pay();   // label is Electronic   -> Electronic
```

`p.Pay()` prints `Product` because the label still sees the original slot. `Electronic.Pay` is a different method, so the real object is not consulted.

Change `new` to `override` and both lines print `Electronic`. One slot, child body, real object wins for both labels.

**Trap.** Saying "`new` is a safer override." It is a name collision. Teams avoid `new` on methods. You should be able to explain it, then choose `override` when the child must be seen through a parent label. Use `new` only when you must keep a parent method and the names collide, which is rare.

---

## 5. Constructors — who runs first

Two different things happen, in opposite directions.

- A value written **beside the field** is a field setup. These run from the child up toward the parent, before any constructor body.
- A constructor **body** runs from the parent down toward the child. The parent body finishes before the child body starts.

If you do not write `: base(...)`, C# inserts `: base()` for you. The parent must have a matching constructor. Your `ElectronicProduct` already does the explicit form:

```csharp
public ElectronicProduct()
    : base("called from the child")
{
}
```

Full order for `new Electronic()`:

```text
new Electronic()
      |
      |  memory is cleared
      |  every field is 0, null, or false
      v
[1] Electronic field setup            <-- "UPI" written beside the field
      v
[2] Product field setup
      v
[3] Product constructor body          <-- parent body, after both field setups
      v
[4] Electronic constructor body       <-- assignments written in this body
```

```csharp
public class Product
{
    public Product()
    {
        Console.WriteLine("3. parent body");
    }
}

public class Electronic : Product
{
    private readonly string channel = "UPI";   // step 1, before any body

    public Electronic()
    {
        Console.WriteLine($"4. child body, channel = {channel}");
    }
}
```

```text
3. parent body
4. child body, channel = UPI
```

Nothing prints during field setup, so this program only shows the two bodies. The parent body still runs first. `new Electronic()` always walks into `Product` before the child body.

### The trap: a replaceable call inside the parent constructor

```csharp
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
```

`new Electronic()` prints:

```text
channel = [UPI]
child body
```

`Pay()` is already the child version, and the line `channel = "UPI"` has already run, because field setup happens before the parent body. That is why the brackets contain `UPI`.

The hole is anything assigned **inside the child constructor body**. That body has not run yet. Split the two kinds of assignment:

```csharp
public class Electronic : Product
{
    private readonly string setBesideField = "UPI";
    private string setInBody;

    public Electronic()
    {
        setInBody = "UPI";
        Console.WriteLine("child body");
    }

    public override void Pay() =>
        Console.WriteLine($"beside field = [{setBesideField}], in body = [{setInBody}]");
}
```

`new Electronic()` prints:

```text
beside field = [UPI], in body = []
child body
```

`setBesideField` is already `"UPI"`. `setInBody` is still null, so the second pair of brackets is empty. `null` is printed as blank inside an interpolated string. The assignment `setInBody = "UPI"` happens on the next line of the story, in the child body.

```text
[1] child field setup     setBesideField = "UPI"
[2] parent field setup
[3] parent body --calls Pay()-->  sees "UPI" and null
[4] child body            setInBody = "UPI"   <-- too late for that call
```

**Rule you can say in an interview:** field values written beside the field are ready before any constructor body. Values assigned in the child body are not ready while the parent body is running. A constructor should not call `virtual` or `abstract` methods, because the override runs before the child body has finished building the object.

---

## 6. Abstract class and interface

Both express "this type has a hole that a real class must fill." They are used for different jobs.

```text
abstract class                         interface
"a half-built parent"                  "a promise, with no parent relationship"

one parent only                        a class can keep many promises
fields, constructors, real methods     no instance fields
shared data and shared steps           a capability others can rely on
cannot be created with new             cannot be created with new
```

```csharp
public abstract class Payment
{
    public string Customer { get; }

    protected Payment(string customer) => Customer = customer;

    public abstract void Pay(decimal amount);          // hole: each child fills it

    public void Audit() => Console.WriteLine($"audit {Customer}");  // shared, already done
}

public interface IRefund
{
    void Refund(decimal amount);                       // a separate promise
}

public class CardPayment : Payment, IRefund
{
    public CardPayment(string customer) : base(customer) { }

    public override void Pay(decimal amount) => Console.WriteLine($"card {amount}");

    public void Refund(decimal amount) => Console.WriteLine($"refund {amount}");
}
```

`Payment bill = new Payment("Asha");` does not compile. `Payment` is unfinished. `new CardPayment("Asha")` is fine.

A second parent class is illegal:

```csharp
class CardPayment : Payment, AnotherBase { }   // does not compile
```

A second interface is legal:

```csharp
class CardPayment : Payment, IRefund, IReceiptPrinter { /* must implement all members */ }
```

### Which one to pick

| You need | Pick |
| --- | --- |
| Shared fields, a constructor, and a few real methods | `abstract class` |
| "This object can be refunded", and unrelated types may need the same promise | `interface` |
| Both the shared pipeline and an optional extra promise | abstract parent **plus** an interface, as above |

Since C# 8 an interface may carry a default method body. That body is a fallback, not a place for fields or constructors. If the types share state, keep the abstract class. Interviewers ask this to see whether you reach for an interface just because it is fashionable.

**Trap.** Putting `Pay` on an interface and also copying the same logging into every class. The shared steps belong on the abstract parent. The optional capability (`IRefund`) stays an interface so a type that cannot refund is not forced to pretend.

---

## 7. `sealed` — closing the door

`sealed` on a class means "nobody may inherit this."

```csharp
public sealed class WalletPayment : Payment
{
    public WalletPayment(string customer) : base(customer) { }
    public override void Pay(decimal amount) => Console.WriteLine($"wallet {amount}");
}

public class GoldWallet : WalletPayment { }   // does not compile
```

`sealed` on an **override** means "this replacement is the last one." Children may still exist; they just cannot replace that method again.

```csharp
public class CardPayment : Payment
{
    public CardPayment(string customer) : base(customer) { }

    public sealed override void Pay(decimal amount) => Console.WriteLine($"card {amount}");
}

public class GoldCard : CardPayment
{
    public GoldCard(string customer) : base(customer) { }

    public override void Pay(decimal amount) => Console.WriteLine("gold");  // does not compile
}
```

Seal a class when you have finished the hierarchy (`string` is sealed). Seal an override when a further child would break a security or money rule, such as card validation.

**Trap.** `sealed` on a method that is not an override. `public sealed void Pay()` on its own does not compile. You seal the class, or you seal an `override`.

---

## 8. Checking the real object: `is`, `as`, and a cast

The label `Payment` cannot see `Refund`, even when the real object is a card. You look past the label first.

```csharp
Payment bill = new CardPayment("Asha");

bill.Audit();          // fine, Audit is on the label
bill.Refund(10m);      // does not compile, Payment has no Refund
```

Three ways to look past the label:

```csharp
// 1. is — a yes/no question. Pattern form also opens a tighter label.
if (bill is IRefund refundable)
{
    refundable.Refund(10m);
}

// 2. as — try, and get null when the object is not that type.
IRefund? maybe = bill as IRefund;
if (maybe is not null)
{
    maybe.Refund(10m);
}

// 3. cast — you are sure. A wrong guess throws InvalidCastException.
((IRefund)bill).Refund(10m);
```

| Form | Failure looks like | Use it when |
| --- | --- | --- |
| `is` | `false` | You need a branch, which is the usual case |
| `as` | `null` | You want the converted reference and will null-check |
| `(Type)value` | exception | A failed check here is a bug, not a normal case |

`as` works with classes and interfaces, not with plain `int` or `decimal`. For those, use `is`.

**Trap.** Casting "because we know it is a card" inside a method that accepts every `Payment`. The day a wallet arrives, that cast throws. Prefer `is IRefund`.

---

## 9. Liskov Substitution — the child must keep the parent's promise

If a method accepts `Payment`, every child must be drop-in safe there. Callers should not need to ask "which child is this?" before using parent behavior.

The parent promise in this snippet is small: `Pay` takes a positive amount and collects it.

```csharp
public static void Checkout(Payment bill, decimal amount)
{
    bill.Pay(amount);
}
```

`CardPayment`, `UpiPayment`, and `WalletPayment` can all be passed in. Checkout stays correct.

A child breaks the promise when it surprises that caller:

- `Pay` throws for a normal positive amount ("UPI only works on Tuesdays").
- `Pay` ignores `amount` and always collects 1 rupee.
- `Pay` demands extra data the parent never mentioned, and there is no way to supply it through `Payment`.

```csharp
public class SurprisePay : Payment
{
    public SurprisePay(string customer) : base(customer) { }

    public override void Pay(decimal amount)
    {
        if (amount < 1000)
            throw new InvalidOperationException("too small");  // parent never said this
        Console.WriteLine(amount);
    }
}
```

`Checkout(new SurprisePay("Asha"), 50m)` blows up. `Checkout` did exactly what `Payment` allows. The child added a stricter rule. That is a Liskov failure.

Fix it by widening the parent so the rule is visible (`Pay` documents a minimum, or returns a result), or by not inheriting.

A good interview sentence: "I can pass any child where the parent is expected, and the parent's rules still hold." Different internals are fine. A different contract is not.

**Trap.** A demo that inherits just to reuse four lines. Reuse is not a parent relationship. Section 10 is the alternative.

---

## 10. Composition — "has a", when "is a" is a lie

Inheritance says the child **is** a parent. Composition says the object **has** another object and asks it for help.

```text
IS-A  (inheritance)                HAS-A  (composition)

        Payment                    CardPayment
       /    |    \                 + fee rule  ----->  PercentFee
     Card  UPI  Wallet             + notifier  ----->  SmsNotifier
```

This inheritance looks tidy for a week, then it multiplies:

```text
CardPayment
CardPaymentWithPercentFee
CardPaymentWithFlatFee
UpiPaymentWithPercentFee
UpiPaymentWithFlatFee
WalletPaymentWithPercentFee
...
```

Fee math is not a kind of payment. It is a helper the payment **has**.

```csharp
public interface IFeeRule
{
    decimal FeeFor(decimal amount);
}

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
```

```csharp
public class CardPayment : Payment
{
    private readonly IFeeRule fees;

    public CardPayment(string customer, IFeeRule fees) : base(customer)
    {
        this.fees = fees;
    }

    public override void Pay(decimal amount)
    {
        decimal fee = fees.FeeFor(amount);
        Console.WriteLine($"card debit {amount + fee}");
    }
}
```

```csharp
Payment a = new CardPayment("Asha", new PercentFee(2));
Payment b = new CardPayment("Asha", new FlatFee(10));
```

Same card class, two fee rules, no extra subclasses. The rule can be swapped while you wire the object.

**How to choose**

- Inherit when the new type truly is the parent and must be passed to methods that accept the parent.
- Compose when you want to mix behaviors (fee, notifier, retry) or when a "child" would break parent rules.
- Prefer composition when you only wanted to reuse code.

Interviewers like the phrase: "inherit the type, inject the behavior."

---

## 11. Template Method and Strategy

These two patterns are the practical reason inheritance and composition show up in payment code. They solve different problems. You can use both in one class.

### Template Method — the parent owns the steps

Every payment follows the same story: check the amount, collect money, write a receipt. (The fee step is added with a strategy under "Putting them together".) The story stays in the parent. A child fills only the step that is truly different.

```mermaid
flowchart TD
    A["Process(amount)  — parent, not virtual"] --> B["Check amount  — parent"]
    B --> C["Collect  — abstract, child fills this"]
    C --> D["Write receipt  — parent"]
```

```csharp
public abstract class Payment
{
    public string Customer { get; }
    protected Payment(string customer) => Customer = customer;

    public void Process(decimal amount)          // the fixed story
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        Collect(amount);
        Console.WriteLine($"receipt for {Customer}: {amount}");
    }

    protected abstract void Collect(decimal amount);   // the blank
}

public sealed class UpiPayment : Payment
{
    public UpiPayment(string customer) : base(customer) { }

    protected override void Collect(decimal amount) =>
        Console.WriteLine($"UPI collect {amount}");
}
```

Callers use `Process`, not `Collect`. A child cannot skip the amount check or the receipt when paying through `Process`, because those live in the parent.

Use a template when the sequence is part of the business rule and only one or two steps change per type.

### Strategy — the helper owns a whole swappable job

A strategy is the fee rule from section 10. The payment does not inherit `PercentFee`. It receives an `IFeeRule` and asks it to work.

```text
Process(amount)
    |
    +-- asks feeRule.FeeFor(amount)     // whichever rule was handed in
    +-- Collect(amount + fee)
    +-- receipt
```

Use a strategy when:

- the whole calculation can be replaced,
- the replacement is not a new kind of payment,
- you may want to choose it while building the object (or later).

### Putting them together

```text
Payment.Process                         Template Method (fixed story)
    |
    +-- feeRule.FeeFor(...)             Strategy (injected)
    +-- Collect(...)                    blank filled by Card / UPI / Wallet
    +-- receipt
```

| Question | Template Method | Strategy |
| --- | --- | --- |
| What varies? | A step inside a fixed story | A whole job |
| How is it plugged in? | A child class overrides the step | An object is passed in |
| Can the caller skip a step? | No, the parent runs the story | The owner decides when to ask |
| Payment example | Card vs UPI vs wallet collection | Percent fee vs flat fee |

**Trap.** A class hierarchy whose only difference is a number (`Percent2Card`, `Percent5Card`). That number is a strategy. A hierarchy that copies the same validate-debit-receipt sequence into every class missed the template.

---

## 12. Sentences that score in an interview

- "`override` replaces one shared method. `new` adds a second method the parent label cannot see."
- "The variable's type decides what you may call. The real object decides which replacement runs."
- "Values written beside a field are assigned before any constructor body. The parent body still runs before the child body, so a value assigned only in the child body is not ready yet. I do not call replaceable methods from a constructor."
- "An abstract class is the unfinished parent with shared state. An interface is an extra promise. A class gets one parent and many interfaces."
- "`is` asks. `as` returns null. A direct cast throws. I use `is` when several payment types share one label."
- "Any child passed as the parent must keep the parent's rules."
- "I inherit for 'is a kind of payment'. I inject a fee rule instead of making a subclass per percentage."
- "Template Method locks the story. Strategy swaps one job without a new subclass."

---

## 13. Assignment — one checkout, every idea

Build this yourself in `Inheritance-Practice`. Do not paste a finished design from elsewhere. The notes above are the vocabulary; the structure of this program is yours.

### Story

A shop checks out one customer with one of three instruments: **card**, **UPI**, or **wallet**. Some instruments can be refunded. Fees follow a rule that is chosen when the payment is created.

### What to build

1. An abstract `Payment` with a customer name set only through a constructor. Child constructors must chain to it with `: base(...)`.
2. A public `Process(decimal amount)` on `Payment` that is **not** replaceable. It is the only way to pay. Inside it, in this order: reject an amount that is not positive, ask a fee rule for the fee, collect the total, print a one-line receipt only if collection succeeded. Collection is the step each child fills in, so it needs a way to report failure (for example, by returning `bool`). State this possibility in the `Payment` contract.
3. Three types: `CardPayment`, `UpiPayment`, `WalletPayment`. Each collects in its own words (one `Console.WriteLine` is enough). A wallet remembers a balance and refuses, with a clear result or message, when the balance is too small. That refusal must make sense for a caller who only has a `Payment` label. Do not invent a stricter rule the parent forgot to mention.
4. A fee strategy with at least two rules, percent and flat. Pass the rule into the constructor. Do not create `CardWithPercent` style classes.
5. An `IRefund` promise implemented only by the instruments that can refund. From `Main`, store every payment in a `List<Payment>`, pay each one, then refund 10 rupees only when the real object has that promise. Use `is` or `as`. Do not cast blindly.
6. Seal one class, or seal one override, and leave a short comment naming the class that must not replace that behavior.
7. In one override, call `base` so shared parent work still runs. You choose which method. It must be a `virtual` method that has a body (an `abstract` method has nothing to call). It has to be a real reuse, not an empty call.
8. A separate tiny demo, not used by checkout: a `Print()` method hidden with `new`, called once through a parent label and once through a child label, with a comment stating which line prints which text.
9. No replaceable method calls from any constructor.

### What good looks like

- `Main` can checkout card, UPI, and a funded wallet through the same `Process` method.
- An underfunded wallet does not take the parent by surprise.
- Swapping `PercentFee` for `FlatFee` needs no new payment class.
- A payment that does not implement `IRefund` is skipped safely.
- Constructors only assign fields.

### Hand back

Reply with the files you changed and a few lines on:

- which step is the template, and which object is the strategy,
- why each child is still safe to pass as `Payment`,
- what your sealed member is protecting.

I will review it like a pull request, then add one new requirement. Do not ask for the solution before that review.
