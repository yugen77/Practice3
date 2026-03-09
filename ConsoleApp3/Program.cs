using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите ε: ");
        double eps = Convert.ToDouble(Console.ReadLine());

        double a_prev2 = 1; // a1
        double a_prev1 = 2; // a2
        int n = 2;

        Console.WriteLine($"a1 = {a_prev2}");
        Console.WriteLine($"a2 = {a_prev1}");

        while (true)
        {
            double a_curr = (a_prev1 + a_prev2) / 2.0;
            n++;
            Console.WriteLine($"a{n} = {a_curr:f6}");

            if (Math.Abs(a_curr - a_prev1) < eps)
            {
                Console.WriteLine($"\nНаименьший номер n = {n}");
                Console.WriteLine($"|a{n} - a{n - 1}| = {Math.Abs(a_curr - a_prev1):f6} < ε = {eps}");
                break;
            }

            a_prev2 = a_prev1;
            a_prev1 = a_curr;
        }
    }
}