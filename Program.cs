using System;

namespace MethodClassAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // creating the class
            MathClass math = new MathClass();

            // calling the method normally
            math.DoMath(5, 20);

            // calling the method using named parameters
            math.DoMath(firstNum: 3, secondNum: 15);

            // keeps the console window open
            Console.ReadLine();
        }
    }
}
