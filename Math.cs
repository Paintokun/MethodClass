using System;

namespace MethodClassAssignment
{
    class MathClass
    {
        // this method does math on the first number and prints the second number
        public void DoMath(int firstNum, int secondNum)
        {
            // doing a math operation on the first number
            int result = firstNum + 10;

            // printing the results
            Console.WriteLine("Result of math on first number: " + result);
            Console.WriteLine("Second number: " + secondNum);
        }
    }
}
