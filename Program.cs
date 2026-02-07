using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathApp
{
    class ProMathProgram
    {
        static void Main(string[] args)
        {
            int numberOne = -8;
            int numberTwo = 5;
            int numberThree = 9;

            int absValue = Math.Abs(numberOne);
            Console.WriteLine("Absolute value: " +  absValue);

            int biggerNumber = Math.Max(numberOne, numberTwo);
            Console.WriteLine("Bigger Number: " + biggerNumber);

            int smaller = Math.Min(numberOne, numberTwo);
            Console.WriteLine("Smaller Number: " + smaller);

            double squareRoot = Math.Sqrt(numberThree);
            Console.WriteLine( "Square root: " + squareRoot);

            double power = Math.Pow(numberTwo, 2);
            Console.WriteLine("Power: " + power);

            Console.ReadLine();
        }
    }
}
