using System;

namespace LabPractical.Unit2;

public abstract class Shape
{
    public abstract double Area();
    public abstract double Perimeter();

    public void Display()
    {
        Console.WriteLine($"Area: {Area():F2}, Perimeter: {Perimeter():F2}");
    }
}

public class Circle : Shape
{
    private readonly double _radius;

    public Circle(double radius) => _radius = radius;

    public override double Area() => Math.PI * _radius * _radius;
    public override double Perimeter() => 2 * Math.PI * _radius;
}

public class Rectangle : Shape
{
    private readonly double _width;
    private readonly double _height;

    public Rectangle(double width, double height)
    {
        _width = width;
        _height = height;
    }

    public override double Area() => _width * _height;
    public override double Perimeter() => 2 * (_width + _height);
}

public static class Q28_AbstractClassDemo
{
    public static void Main()
    {
        Shape circle = new Circle(5);
        Shape rectangle = new Rectangle(4, 6);

        Console.WriteLine("Circle:");
        circle.Display();

        Console.WriteLine("Rectangle:");
        rectangle.Display();
    }
}

