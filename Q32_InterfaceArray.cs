using System;

namespace LabPractical.Unit2;

public interface IShape
{
    double Area();
}

public class Square : IShape
{
    private readonly double _side;
    public Square(double side) => _side = side;
    public double Area() => _side * _side;
}

public class Triangle : IShape
{
    private readonly double _base;
    private readonly double _height;
    public Triangle(double @base, double height)
    {
        _base = @base;
        _height = height;
    }

    public double Area() => 0.5 * _base * _height;
}

public static class Q32_InterfaceArray
{
    public static void Main()
    {
        IShape[] shapes =
        {
            new Square(4),
            new Triangle(3, 5),
            new Square(2.5)
        };

        for (var i = 0; i < shapes.Length; i++)
        {
            Console.WriteLine($"Shape {i + 1} area = {shapes[i].Area():F2}");
        }
    }
}

