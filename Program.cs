using Stripe.Climate;
using Stripe.Tax;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using Task_7;

namespace Task_7
{

  
    
    }
   


    internal class Program
    {



        static void Main(string[] args)
        {
        /* Q1 */
        //Car car1 = new Car();
        //Car car2 = new Car(1);
        //Car car3 = new Car(2, "Toyota");
        //Car car4 = new Car(3, "Honda", 25000.00m);
        //car1.Display();
        //car2.Display();
        //car3.Display();
        //car4.Display();

        /* Q2 */
        //Calculator calc = new Calculator();
        //int res1 = calc.Sum(5, 10);
        //int res2 = calc.Sum(5, 10, 15);
        //double res3 = calc.Sum(5.5, 10.5);
        //Console.WriteLine("Sum of 5 and 10: " + res1);
        //Console.WriteLine("Sum of 5, 10 and 15: " + res2);
        //Console.WriteLine("Sum of 5.5 and 10.5: " + res3);

        /* Q3 */
        //Child child = new Child(10, 20, 30);
        //child.display();

        /* Q4 */
        //Parent p = new Child(2, 3, 4);
        //Child c = new Child(2, 3, 4);

        //Console.WriteLine(p.Product()); // Parent version
        //Console.WriteLine(c.Product()); // Child version

        /* Q5 */
        // Parent object
        //Parent p = new Parent(2, 3);

        //// Child object
        //Child c = new Child(4, 5, 6);

        //// Polymorphism demo
        //Parent pc = new Child(7, 8, 9);

        //Console.WriteLine(p);   // Calls Parent.ToString()
        //Console.WriteLine(c);   // Calls Child.ToString()
        //Console.WriteLine(pc);  // Calls Child.ToString() بسبب polymorphism

        /* Q6 */
        //Rectangle r = new Rectangle(5, 3);

        //Console.WriteLine("Area: " + r.Area);
        //r.Draw();

        //Console.WriteLine();

        //// Using Interface reference (Polymorphism)
        //IShape shape = new Rectangle(4, 2);

        //Console.WriteLine("Area: " + shape.Area);
        //shape.Draw();

        /* Q7 */
        //IShape shape = new Cercile(5);

        //shape.Draw();
        //shape.PrintDetails();
        //Default implementations in interfaces (introduced in C# 8.0) let you put actual method logic inside an interface — not just method signatures.

        /* Q8 */
        //IMovable movable = new Car();  // Interface reference

        //movable.Move();  // Call method

        /* Q9 */
        //File file = new File();

        //file.Read();
        //file.Write();

        /* Q10 */
        //ectangle rect = new Rectangle(5, 3);

        //rect.Draw();

        //double area = rect.CalculateArea();
        //Console.WriteLine($"Area = {area}");

        /*--------------part2---------------*/

        /* Q1 */
        /*
         | Feature             | Class               | Struct                           |
| ------------------- | ------------------- | -------------------------------- |
| Type                | Reference type      | Value type                       |
| Stored in memory    | Heap                | Stack (usually)                  |
| Inheritance         | Supported           | Not supported                    |
| Default constructor | Allowed             | Not allowed (custom)             |
| Nullability         | Can be null         | Cannot be null (unless nullable) |
| Performance         | Slower (heap alloc) | Faster (stack alloc)             |

         */

        /* Q2 */
        /*
        | Relationship | Meaning | Example idea |
| ------------ | ------------------------ | ------------------------- |
| Inheritance | “Is - A”                   | Dog is an Animal |
| Association | “Uses / Knows”           | Teacher uses Book         |
| Aggregation | “Has - A(weak)”           | Team has Players          |
| Composition | “Has - A(strong)”         | House has Rooms           |
| Dependency | “Depends on temporarily” | Order uses PaymentService |
        */

    }
}

