using System;

namespace LabPractical.Unit2;

public class Person
{
    public string Name { get; }

    public Person(string name) => Name = name;

    public virtual void Describe() => Console.WriteLine($"Person: {Name}");
}

public class Student : Person
{
    public string Course { get; }

    public Student(string name, string course) : base(name) => Course = course;

    public override void Describe() => Console.WriteLine($"Student: {Name}, Course: {Course}");
}

public class GraduateStudent : Student
{
    public string ThesisTopic { get; }

    public GraduateStudent(string name, string course, string thesis) : base(name, course) =>
        ThesisTopic = thesis;

    public override void Describe() => Console.WriteLine($"Graduate Student: {Name}, Thesis: {ThesisTopic}");
}

public class Teacher : Person
{
    public string Subject { get; }

    public Teacher(string name, string subject) : base(name) => Subject = subject;

    public override void Describe() => Console.WriteLine($"Teacher: {Name}, Subject: {Subject}");
}

public static class Q30_InheritanceDemo
{
    public static void Main()
    {
        Person[] people =
        {
            new Person("Alex"),
            new Student("Bina", "C#"),
            new GraduateStudent("Carla", "AI", "Neural Networks"),
            new Teacher("David", "Mathematics")
        };

        foreach (var person in people)
        {
            person.Describe();
        }
    }
}

