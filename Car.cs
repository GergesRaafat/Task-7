using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_7
{
    /* Q1 */
    class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public decimal Price { get; set; }

        // Constructor to initialize properties
        public Car()
        {
            Id = 0;
            Brand = "Unknown";
            Price = 0.0m;
        }
        public Car(int id)
        {
            Id = id;
            Brand = "Unknown";
            Price = 0.0m;
        }
        public Car(int id, string brand)
        {
            Id = id;
            Brand = brand;
            Price = 0.0m;
        }
        public Car(int id, string brand, decimal price)
        {
            Id = id;
            Brand = brand;
            Price = price;
        }
        public void Display()
        {
            Console.WriteLine($"Id: {Id}, Brand: {Brand}, Price: {Price}");
        }
        /*
        //In C#, the compiler automatically generates a parameterless default constructor only when no constructors are defined.
        //When a custom constructor is implemented, the compiler suppresses the default one to give the developer full control
        //over object initialization and to prevent objects from being created in an uninitialized or invalid state.
        */
    }
}
