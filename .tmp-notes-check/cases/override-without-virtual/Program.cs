class Product { public void Pay() => Console.WriteLine("Product"); }
class Electronic : Product { public override void Pay() => Console.WriteLine("Electronic"); }
new Electronic();
