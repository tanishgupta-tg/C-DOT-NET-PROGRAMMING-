using System;

namespace LabPractical.Unit2;

public class Animal
{
    public string Name { get; }

    public Animal(string name) => Name = name;

    public virtual void Speak()
    {
        Console.WriteLine($"{Name} makes a sound.");
    }
}

public class Dog : Animal
{
    public Dog(string name) : base(name)
    {
    }

    public override void Speak()
    {
        base.Speak();
        Console.WriteLine($"{Name} barks: Woof!");
    }
}

public static class Q37_BaseKeywordDemo
{
    public static void Main()
    {
        Animal dog = new Dog("Buddy");
        dog.Speak();
    }
}

