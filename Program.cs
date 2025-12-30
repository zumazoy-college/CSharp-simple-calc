using System;

namespace n2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите математическую операцию(+, -, *, /, %): ");
            string op = Console.ReadLine();

            Console.Write("Введите первое число: ");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите второе число: ");
            int b = Convert.ToInt32(Console.ReadLine());

            int res;
            switch(op)
            {
                case "+":
                    {
                        res = a + b;
                        Console.WriteLine("Результат сложения: " + res);
                        break;
                    }
                case "-":
                    {
                        res = a - b;
                        Console.WriteLine("Результат вычитания: " + res);
                        break;
                    }
                case "*":
                    {
                        res = a * b;
                        Console.WriteLine("Результат умножения: " + res);
                        break;
                    }
                case "/":
                    {
                        if(b == 0)
                        {
                            Console.WriteLine("Делить на ноль нельзя.");
                        }
                        else
                        {
                            res = a / b;
                            Console.WriteLine("Результат деления: " + res);
                        }
                        break;
                    }
                case "%":
                    {
                        if (b == 0)
                        {
                            Console.WriteLine("Делить на ноль нельзя.");
                        }
                        else
                        {
                            res = a % b;
                            Console.WriteLine("Результат деления с остатком: " + res);
                        }
                        break;
                    }
                default: 
                    {
                        Console.WriteLine("Введите правильную операцию!");
                        break;
                    }
            }
        }
    }
}