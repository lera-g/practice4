using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Введите a: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Введите b: ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("Введите шаг h: ");
            double h = double.Parse(Console.ReadLine());

            if (h <= 0)
                throw new Exception("Шаг должен быть больше 0");

            if (a > b)
                throw new Exception("Левая граница должна быть меньше правой");

            Console.WriteLine("\n x\t\tF(x)");

            for (double x = a; x <= b; x += h)
            {
                try
                {
                    double sin = Math.Sin(x);

                    if (Math.Abs(sin) < 1e-10)
                        throw new DivideByZeroException("sin(x) = 0");

                    double fx = 2 / (sin * sin) + 1;

                    Console.WriteLine($"{x:F3}\t\t{fx:F3}");
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine($"{x:F3}\t\tОшибка: {ex.Message}");
                }
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка ввода: нужно вводить числа.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
    }
}