abstract class Payment { public Payment(string customer) {} public abstract void Pay(decimal amount); }
class App { static void Main() { Payment bill = new Payment("Asha"); } }
