using System;

namespace LabPractical;

public readonly struct ComplexNumber
{
    public double Real { get; }
    public double Imaginary { get; }

    public ComplexNumber(double real, double imaginary)
    {
        Real = real;
        Imaginary = imaginary;
    }

    public static ComplexNumber operator +(ComplexNumber left, ComplexNumber right) =>
        new(left.Real + right.Real, left.Imaginary + right.Imaginary);

    public static ComplexNumber operator -(ComplexNumber left, ComplexNumber right) =>
        new(left.Real - right.Real, left.Imaginary - right.Imaginary);

    public override string ToString() => $"{Real} {(Imaginary < 0 ? "-" : "+")} {Math.Abs(Imaginary)}i";
}

public static class Q27_OperatorOverloading
{
    public static void Main()
    {
        var a = new ComplexNumber(2, 3);
        var b = new ComplexNumber(1, -4);

        Console.WriteLine($"a = {a}");
        Console.WriteLine($"b = {b}");
        Console.WriteLine($"a + b = {a + b}");
        Console.WriteLine($"a - b = {a - b}");
    }
}

