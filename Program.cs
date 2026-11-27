using System;
using System.Text;

namespace Lab34_Variant7
{
    public delegate int MatrixSumDelegate(int[,] matrix);

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            int[,] matrix = new int[,]
            {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };

            // 1. Анонімний метод через делегат
            MatrixSumDelegate sumAnonymous = delegate (int[,] arr)
            {
                int sum = 0;
                for (int i = 0; i < arr.GetLength(0); i++)
                    for (int j = 0; j < arr.GetLength(1); j++)
                        sum += arr[i, j];
                return sum;
            };

            // 2. Лямбда-вираз через делегат
            MatrixSumDelegate sumLambda = (arr) =>
            {
                int sum = 0;
                foreach (int item in arr)
                    sum += item;
                return sum;
            };

            Console.WriteLine($"Сума елементів матриці (анонімний метод): {sumAnonymous(matrix)}");
            Console.WriteLine($"Сума елементів матриці (лямбда-вираз): {sumLambda(matrix)}");

            // 3. Робота з компонентом та подією переповнення розрядної сітки
            Console.WriteLine("\n--- Арифметика з цілими числами ---");
            IntegerArithmetic calc = new IntegerArithmetic();
            calc.OverflowOccurred += Calc_OverflowOccurred;

            Console.WriteLine($"150 + 250 = {calc.Add(150, 250)}");
            Console.WriteLine($"1000 - 450 = {calc.Subtract(1000, 450)}");
            Console.WriteLine($"Спроба додати int.MaxValue + 10:");
            calc.Add(int.MaxValue, 10);

            Console.WriteLine($"Спроба помножити 100000 * 50000:");
            calc.Multiply(100000, 50000);
        }

        private static void Calc_OverflowOccurred(object? sender, ArithmeticOverflowEventArgs e)
        {
            Console.WriteLine($"[ПОДІЯ] Переповнення розрядної сітки! Джерело: {sender?.GetType().Name}, Операція: {e.Operation} ({e.FirstOperand} і {e.SecondOperand})");
        }
    }
}