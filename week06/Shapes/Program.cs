using System;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes = new List<Shape>();
        shapes.Add(new Square("Red", 22));
        shapes.Add(new Circle("Green", 9));
        shapes.Add(new Rectangle("Yellow", 3.34, 4.7));

        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"{shape.GetColor()} {shape.GetArea()}");
        }
    }
}