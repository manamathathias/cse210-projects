using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Test each shape on its own
        Square square = new Square("Red", 4);
        Console.WriteLine($"Square: {square.GetColor()}, area = {square.GetArea()}");

        Rectangle rect = new Rectangle("Blue", 3, 5);
        Console.WriteLine($"Rectangle: {rect.GetColor()}, area = {rect.GetArea()}");

        Circle circle = new Circle("Green", 2);
        Console.WriteLine($"Circle: {circle.GetColor()}, area = {circle.GetArea():F2}");

        Console.WriteLine();

        // Build a list of shapes and loop through it
        List<Shape> shapes = new List<Shape>();
        shapes.Add(square);
        shapes.Add(rect);
        shapes.Add(circle);

        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"Color: {shape.GetColor()}, Area: {shape.GetArea():F2}");
        }
    }
}