using System;

abstract class Beverage
{
    public abstract string GetDescription();
    public abstract double Cost();
}

class Espresso : Beverage
{
    public override string GetDescription() => "Espresso";
    public override double Cost() => 800;
}

class Tea : Beverage
{
    public override string GetDescription() => "Tea";
    public override double Cost() => 500;
}

class Latte : Beverage
{
    public override string GetDescription() => "Latte";
    public override double Cost() => 1000;
}

class Mocha : Beverage
{
    public override string GetDescription() => "Matcha";
    public override double Cost() => 1200;
}

abstract class BeverageDecorator : Beverage
{
    protected Beverage beverage;

    public BeverageDecorator(Beverage b)
    {
        beverage = b;
    }
}

class Milk : BeverageDecorator
{
    public Milk(Beverage b) : base(b) { }

    public override string GetDescription() => beverage.GetDescription() + ", Milk";
    public override double Cost() => beverage.Cost() + 200;
}

class Sugar : BeverageDecorator
{
    public Sugar(Beverage b) : base(b) { }

    public override string GetDescription() => beverage.GetDescription() + ", Sugar";
    public override double Cost() => beverage.Cost() + 100;
}

class WhippedCream : BeverageDecorator
{
    public WhippedCream(Beverage b) : base(b) { }

    public override string GetDescription() => beverage.GetDescription() + ", Whipped Cream";
    public override double Cost() => beverage.Cost() + 300;
}

class Syrup : BeverageDecorator
{
    public Syrup(Beverage b) : base(b) { }

    public override string GetDescription() => beverage.GetDescription() + ", Syrup";
    public override double Cost() => beverage.Cost() + 250;
}

// ================= АДАПТЕР =================

interface IPaymentProcessor
{
    void ProcessPayment(double amount);
}

class PayPalPaymentProcessor : IPaymentProcessor
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"PayPal payment: {amount}");
    }
}

class StripePaymentService
{
    public void MakeTransaction(double totalAmount)
    {
        Console.WriteLine($"Stripe transaction: {totalAmount}");
    }
}

class StripePaymentAdapter : IPaymentProcessor
{
    private StripePaymentService stripe = new StripePaymentService();

    public void ProcessPayment(double amount)
    {
        stripe.MakeTransaction(amount);
    }
}

// второй сервис

class CryptoPaymentService
{
    public void SendCrypto(double sum)
    {
        Console.WriteLine($"Crypto payment: {sum}");
    }
}

class CryptoPaymentAdapter : IPaymentProcessor
{
    private CryptoPaymentService crypto = new CryptoPaymentService();

    public void ProcessPayment(double amount)
    {
        crypto.SendCrypto(amount);
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Drinks");

        Beverage order = new Espresso();
        order = new Milk(order);
        order = new Sugar(order);
        order = new WhippedCream(order);

        Console.WriteLine(order.GetDescription());
        Console.WriteLine("Cost: " + order.Cost());

        Beverage order2 = new Latte();
        order2 = new Syrup(order2);
        order2 = new Milk(order2);

        Console.WriteLine(order2.GetDescription());
        Console.WriteLine("Cost: " + order2.Cost());

        Console.WriteLine("\n Payments");

        IPaymentProcessor paypal = new PayPalPaymentProcessor();
        paypal.ProcessPayment(5000);

        IPaymentProcessor stripe = new StripePaymentAdapter();
        stripe.ProcessPayment(7000);

        IPaymentProcessor crypto = new CryptoPaymentAdapter();
        crypto.ProcessPayment(9000);
    }
}