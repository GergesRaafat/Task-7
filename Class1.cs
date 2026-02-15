using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_7
{
    //internal class Class1
    //{
    /* Q3 */
    //class Parent
    //{
    //    // Properties
    //    public int X { get; set; }
    //    public int Y { get; set; }

    //    // Constructor to initialize X and Y
    //    public Parent(int x, int y)
    //    {
    //        X = x;
    //        Y = y;
    //        Console.WriteLine("Parent constructor called");
    //    }

    //}
    //class Child : Parent
    //{
    //    // Constructor that calls the base class constructor
    //    public int Z { get; set; }

    //    public Child(int x, int y, int z) : base(x, y)
    //    {

    //        Console.WriteLine("Child constructor called");
    //        Z = z;
    //    }

    //    public void display()
    //    {
    //        Console.WriteLine($"X = {X}, Y = {Y}, Z = {Z}");
    //    }
    //}

    /* Q4 */
    //class Parent
    //{
    //    public int X { get; set; }
    //    public int Y { get; set; }

    //    public Parent(int x, int y)
    //    {
    //        X = x;
    //        Y = y;
    //    }
    //    public virtual int Product()
    //    {
    //        return X * Y;
    //    }
    //    }
    //class Child : Parent
    //{
    //    public int Z { get; set; }
    //    public Child(int x, int y, int z) : base(x, y)
    //    {
    //        Z = z;
    //    }
    //    public override int Product()
    //    {
    //        return X * Y * Z;
    //    }
    //}
    /*
     Using the new keyword hides the base class method, and the executed method depends on the reference type.
    Using the override keyword provides true polymorphism, where the method executed depends on the actual object type at runtime.
     */

    /* Q5 */
    //class Parent
    //{
    //    public int X { get; set; }
    //    public int Y { get; set; }

    //    public Parent(int x, int y)
    //    {
    //        X = x;
    //        Y = y;
    //    }

    //    // Override ToString in Parent
    //    public override string ToString()
    //    {
    //        return $"({X}, {Y})";
    //    }
    //}
    //class Child : Parent
    //{
    //    public int Z { get; set; }

    //    public Child(int x, int y, int z) : base(x, y)
    //    {
    //        Z = z;
    //    }

    //    // Override ToString in Child
    //    public override string ToString()
    //    {
    //        return $"({X}, {Y}, {Z})";
    //    }
    //}
    /*
     ToString() is often overridden in custom classes to provide a meaningful string representation of an object’s data instead of the default class name. 
    This improves readability, debugging, logging, and user interface display, and supports polymorphic behavior when dealing with inherited classes.
     */

    /* Q8 */
    //interface IMovable
    //{
    //    void Move();
    //}

    //    class car : IMovable
    //    {
    //        public void Move()
    //        {
    //            Console.WriteLine("The car is moving...");
    //        }

    //}
    /*
     Using an interface reference to access implementing class methods is a core OOP concept called polymorphism —
    and it gives you several important design and practical benefits.
     */

    /* Q9 */
    //interface IReadable
    //{
    //    void Read();
    //}
    //interface IWritable
    //{
    //    void Write();
    //}
    //class file : IReadable, IWritable
    //{
    //    public void Read()
    //    {
    //        Console.WriteLine("Reading from file...");
    //    }
    //    public void Write()
    //    {
    //        Console.WriteLine("Writing to file...");
    //    }
    /*
     | Classes                        | Interfaces                                   |
| ------------------------------ | -------------------------------------------- |
| Single inheritance only        | Multiple implementation allowed              |
| Provide state + implementation | Provide contract (+ default methods in C# 8) |

     */


    /* Q10 */
    //public abstract class Shape
    //{
    //    // Virtual method
    //    public virtual void Draw()
    //    {
    //        Console.WriteLine("Drawing Shape");
    //    }

    //    // Abstract method
    //    public abstract double CalculateArea();
    //}
    //public class Rectangle : Shape
    //{
    //    public double Length { get; set; }
    //    public double Width { get; set; }

    //    public Rectangle(double length, double width)
    //    {
    //        Length = length;
    //        Width = width;
    //    }

    //    // Override virtual method
    //    public override void Draw()
    //    {
    //        Console.WriteLine("Drawing Rectangle");
    //    }

    //    // Implement abstract method
    //    public override double CalculateArea()
    //    {
    //        return Length * Width;
    //    }
    //}







}
}
//}