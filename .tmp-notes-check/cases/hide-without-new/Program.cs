class Product { public void Pay() => Console.WriteLine("Product"); }
class Electronic : Product { public void Pay() => Console.WriteLine("Electronic"); }
class App { static void Main() { Product p = new Electronic(); Electronic e = new Electronic(); p.Pay(); e.Pay(); } }
