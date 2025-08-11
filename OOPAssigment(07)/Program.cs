namespace OOPAssigment_07_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Add: " + Maths.Add(5, 5));
            Console.WriteLine("Subtract: " + Maths.Subtract(10, 5));
            Console.WriteLine("Multiply: " + Maths.Multiply(5, 5));
            Console.WriteLine("Divide: " + Maths.Divide(10, 5));
            Console.WriteLine("Power: " + Maths.Power(5, 5));
            Console.WriteLine("Average: " + Maths.Average(new double[] { 5, 15, 10, 20}));

            Maths.ShowOperationCount();
        }
    }
}
