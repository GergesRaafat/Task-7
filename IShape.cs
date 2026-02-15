using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Task_7
{
    /* Q6 */
    interface IShape
    {
        double Area { get; }

        void Draw();
    }

        //class Rectangle : IShape
        //{
        //    public double Length { get; set; }
        //    public double Width { get; set; }

        //    // Constructor
        //    public Rectangle(double length, double width)
        //    {
        //        Length = length;
        //        Width = width;
        //    }

            // Implement Area property
            //public double Area
            //{
            //    get { return Length * Width; }
            //}

            //// Implement Draw method
            //public void Draw()
            //{
            //    Console.WriteLine("Drawing Rectangle...");
            //    //Because an interface is only a contract, not an implementation. 
            //}

            /* Q7 */
            //void PrintDetails()
            //{
            //    Console.WriteLine($"Shape Area = {Area}");
            //}
            //class Cercile : IShape
            //{
            //    public double Radius { get; set; }
            //    // Constructor
            //    public Cercile(double radius)
            //    {
            //        Radius = radius;
            //    }
            //    // Implement Area property
            //    public double Area
            //    {
            //        get { return Math.PI * Radius * Radius; }
            //    }
            //    // Implement Draw method
            //    public void Draw()
            //    {
            //        Console.WriteLine("Drawing Cercile...");
            //        //Because an interface is only a contract, not an implementation. 
            //    }
            //}



        
    }
}
