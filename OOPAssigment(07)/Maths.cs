using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssigment_07_
{
    public static class Maths
    {
        private static int operationCount = 0;

        public static double Add(double a, double b)
        {
            operationCount++;
            return a + b;
        }

        public static double Subtract(double a, double b)
        {
            operationCount++;
            return a - b;
        }

        public static double Multiply(double a, double b)
        {
            operationCount++;
            return a * b;
        }

        public static double Divide(double a, double b)
        {
            operationCount++;
            if (b == 0)
            {
                Console.WriteLine("Error: Division by zero.");
                return 0;
            }
            return a / b;
        }

        public static double Power(double baseValue, int exponent)
        {
            double result = 1;

            if (exponent >= 0)
            {
                for (int i = 0; i < exponent; i++)
                    result *= baseValue;
            }
            else
            {
                for (int i = 0; i < -exponent; i++)
                    result *= baseValue;
                result = 1 / result;
            }

            return result;
        }


        public static double Average(double[] numbers)
        {
            operationCount++;
            double sum = 0;
            foreach (var num in numbers)
            {
                sum += num;
            }
            return sum / numbers.Length;
        }

        public static void ShowOperationCount()
        {
            Console.WriteLine("Total operations performed: " + operationCount);
        }
    
    }
}
