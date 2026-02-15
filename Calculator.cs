using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_7
{
     class Calculator
    {
        /* Q2 */
        // 1. Add two integers
        public int Sum(int a, int b)
        {
            return a + b;
        }

        // 2. Add three integers
        public int Sum(int a, int b, int c)
        {
            return a + b + c;
        }

        // 3. Add two doubles
        public double Sum(double a, double b)
        {
            return a + b;
        }
        /*
         Method overloading improves readability by allowing developers to use the same method name for similar operations, making code easier to understand and maintain.
        It enhances reusability by enabling multiple implementations of a method with different parameters within the same class,
        reducing code duplication and promoting centralized functionality.
         */

    }
}
