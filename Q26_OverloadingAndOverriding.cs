using System;

namespace LabPractical.Unit2;

public class MathOperations
{
    public int Add(int a, int b) => a + b;
    public double Add(double a, double b) => a + b;
    public int Add(int a, int b, int c) => a + b + c;

    public virtual string Describe() => "Base math operations";
}

public class AdvancedMathOperations : MathOperations
{
    public override string Describe() => "Advanced math operations with extra precision";
}

public static class Q26_OverloadingAndOverriding
{
    public static void Main()
    {
        MathOperations basic = new MathOperations();
        MathOperations advanced = new AdvancedMathOperations();

        Console.WriteLine(basic.Describe());
        Console.WriteLine($"Add ints: {basic.Add(2, 3)}");
        Console.WriteLine($"Add doubles: {basic.Add(2.5, 3.75)}");
        Console.WriteLine($"Add three ints: {basic.Add(1, 2, 3)}");

        Console.WriteLine(advanced.Describe());
        Console.WriteLine($"Advanced Add doubles: {advanced.Add(5.1, 2.9)}");
    }
}

