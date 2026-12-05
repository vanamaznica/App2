using System;

class Money
{
    public int Whole;
    public int Cents;

    public Money(int whole, int cents)
    {
        Whole = whole;
        Cents = cents;
        Normalize();
    }

    public void Normalize()
    {
        Whole += Cents / 100;
        Cents = Cents % 100;
    }

    public void SetWhole(int whole)
    {
        Whole = whole;
    }

    public void SetCents(int cents)
    {
        Cents = cents;
        Normalize();
    }

    public void Show()
    {
        Console.WriteLine(Whole + "," + Cents.ToString("D2"));
    }

    public void Reduce(int amount)
    {
        int total = Whole * 100 + Cents;
        total -= amount;
        if (total < 0)
            total = 0;

        Whole = total / 100;
        Cents = total % 100;
    }
}

class Product
{
    public string Name;
    public Money Price;

    public Product(string name, Money price)
    {
        Name = name;
        Price = price;
    }

    public void ReducePrice(int amount)
    {
        Price.Reduce(amount);
    }

    public void Show()
    {
        Console.Write(Name + ": ");
        Price.Show();
    }
}

class Device
{
    public string Name;
    public string Description;

    public Device(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public virtual void Sound()
    {
        Console.WriteLine("device sound");
    }

    public virtual void Show()
    {
        Console.WriteLine(Name);
    }

    public virtual void Desc()
    {
        Console.WriteLine(Description);
    }
}

class Kettle : Device
{
    public Kettle(string name, string description) : base(name, description) { }

    public override void Sound()
    {
        Console.WriteLine("kettle: boiling sound");
    }
}

class Microwave : Device
{
    public Microwave(string name, string description) : base(name, description) { }

    public override void Sound()
    {
        Console.WriteLine("microwave: beep beep");
    }
}

class Car : Device
{
    public Car(string name, string description) : base(name, description) { }

    public override void Sound()
    {
        Console.WriteLine("car: beep beep");
    }
}

class Steamboat : Device
{
    public Steamboat(string name, string description) : base(name, description) { }

    public override void Sound()
    {
        Console.WriteLine("steamboat: toot toot");
    }
}
class MusicalInstrument
{
    public string Name;
    public string Description;
    public string HistoryText;

    public MusicalInstrument(string name, string description, string history)
    {
        Name = name;
        Description = description;
        HistoryText = history;
    }

    public virtual void Sound()
    {
        Console.WriteLine("instrument sound");
    }

    public virtual void Show()
    {
        Console.WriteLine(Name);
    }

    public virtual void Desc()
    {
        Console.WriteLine(Description);
    }

    public virtual void History()
    {
        Console.WriteLine(HistoryText);
    }
}

class Violin : MusicalInstrument
{
    public Violin(string name, string description, string history) : base(name, description, history) { }

    public override void Sound()
    {
        Console.WriteLine("violin: melodious sound");
    }
}

class Trombone : MusicalInstrument
{
    public Trombone(string name, string description, string history) : base(name, description, history) { }

    public override void Sound()
    {
        Console.WriteLine("trombone: loud sound");
    }
}

class Ukulele : MusicalInstrument
{
    public Ukulele(string name, string description, string history) : base(name, description, history) { }

    public override void Sound()
    {
        Console.WriteLine("ukulele: pling pling");
    }
}

class Cello : MusicalInstrument
{
    public Cello(string name, string description, string history) : base(name, description, history) { }

    public override void Sound()
    {
        Console.WriteLine("cello: deep sound");
    }
}

class Program
{
    static void Main()
    {
        Money money = new Money(100, 50);
        Product product = new Product("bread", money);
        product.Show();
        product.ReducePrice(25);
        product.Show();

        Device kettle = new Kettle("electric kettle", "heats water");
        Device microwave = new Microwave("microwave oven", "heats food");
        Device car = new Car("car", "road vehicle");
        Device steamboat = new Steamboat("steamboat", "ship powered by steam");

        kettle.Show();
        kettle.Desc();
        kettle.Sound();

        microwave.Show();
        microwave.Desc();
        microwave.Sound();

        car.Show();
        car.Desc();
        car.Sound();

        steamboat.Show();
        steamboat.Desc();
        steamboat.Sound();

        MusicalInstrument violin = new Violin("violin", "a string instrument", "appeared in italy in the 16th century");
        MusicalInstrument trombone = new Trombone("trombone", "a brass instrument", "developed in europe in the 15th century");
        MusicalInstrument ukulele = new Ukulele("ukulele", "a small four-string instrument", "appeared in hawaii in the 19th century");
        MusicalInstrument cello = new Cello("cello", "a large string instrument", "developed in italy in the 16th century");

        violin.Show();
        violin.Desc();
        violin.Sound();
        violin.History();

        trombone.Show();
        trombone.Desc();
        trombone.Sound();
        trombone.History();

        ukulele.Show();
        ukulele.Desc();
        ukulele.Sound();
        ukulele.History();

        cello.Show();
        cello.Desc();
        cello.Sound();
        cello.History();
    }
}