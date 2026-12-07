
using System;
using System.Text;

namespace P53_CSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.Title = "P53 C#";

            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.Clear();

            // 1

            int a = int.Parse(Console.ReadLine());

            if (a >= 1 && a <= 100)
            {
                if (a % 3 == 0 && a % 5 == 0)
                {
                    Console.WriteLine("Fizz Buzz");
                }
                else if (a % 3 == 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (a % 5 == 0)
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                    Console.WriteLine(a);
                }
            }
            else
            {
                Console.WriteLine("Ошибка");
            }

            // 2 

            double b = double.Parse(Console.ReadLine());
            double c = double.Parse(Console.ReadLine());

            Console.WriteLine(b * c / 100);

            // 3

            int d = int.Parse(Console.ReadLine());
            int e = int.Parse(Console.ReadLine());
            int f = int.Parse(Console.ReadLine());
            int g = int.Parse(Console.ReadLine());

            int num = d * 1000 + e * 100 + f * 10 + g;

            Console.WriteLine(num);

            // 4

            int h = int.Parse(Console.ReadLine());

            if (h >= 100000 && h <= 999999)
            {
                int x = int.Parse(Console.ReadLine());
                int y = int.Parse(Console.ReadLine());

                if (x >= 1 && x <= 6 && y >= 1 && y <= 6)
                {
                    int[] arr = new int[6];

                    for (int i = 5; i >= 0; i--)
                    {
                        arr[i] = h % 10;
                        h /= 10;
                    }

                    int t = arr[x - 1];
                    arr[x - 1] = arr[y - 1];
                    arr[y - 1] = t;

                    for (int i = 0; i < 6; i++)
                    {
                        Console.Write(arr[i]);
                    }

                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine("Ошибка");
                }
            }
            else
            {
                Console.WriteLine("Ошибка");
            }

            // 5

            string s = Console.ReadLine();

            DateTime date = DateTime.ParseExact(s, "dd.MM.yyyy", null);

            string season = "";

            if (date.Month == 12 || date.Month == 1 || date.Month == 2)
            {
                season = "Winter";
            }
            else if (date.Month >= 3 && date.Month <= 5)
            {
                season = "Spring";
            }
            else if (date.Month >= 6 && date.Month <= 8)
            {
                season = "Summer";
            }
            else
            {
                season = "Autumn";
            }

            Console.WriteLine(season + " " + date.DayOfWeek);

            // 6

            Console.WriteLine("1 - fahrenheit to celsius");
            Console.WriteLine("2 - celsius to fahrenheit");

            int choice = int.Parse(Console.ReadLine());
            double temp = double.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    temp = (temp - 32) * 5 / 9;
                    Console.WriteLine(temp);
                    break;

                case 2:
                    temp = temp * 9 / 5 + 32;
                    Console.WriteLine(temp);
                    break;

                default:
                    Console.WriteLine("Ошибка");
                    break;
            }

            // 7

            int n1 = int.Parse(Console.ReadLine());
            int n2 = int.Parse(Console.ReadLine());

            if (n1 > n2)
            {
                int t = n1;
                n1 = n2;
                n2 = t;
            }

            for (int i = n1; i <= n2; i++)
            {
                if (i % 2 == 0)
                {
                    Console.Write(i + " ");
                }
            }

            Console.WriteLine();

            // 8

            int arm = int.Parse(Console.ReadLine());

            int tempArm = arm;
            int count = 0;
            int sum = 0;

            while (tempArm > 0)
            {
                count++;
                tempArm /= 10;
            }

            tempArm = arm;

            while (tempArm > 0)
            {
                int digit = tempArm % 10;
                int power = 1;

                for (int i = 0; i < count; i++)
                {
                    power *= digit;
                }

                sum += power;
                tempArm /= 10;
            }

            if (sum == arm && arm >= 0)
            {
                Console.WriteLine("Число Армстронга");
            }
            else
            {
                Console.WriteLine("Не число Армстронга");
            }

            // 9

            int perfect = int.Parse(Console.ReadLine());

            int sumDiv = 0;

            for (int i = 1; i < perfect; i++)
            {
                if (perfect % i == 0)
                {
                    sumDiv += i;
                }
            }

            if (sumDiv == perfect && perfect > 1)
            {
                Console.WriteLine("Досконале число");
            }
            else
            {
                Console.WriteLine("Не досконале число");
            }

            Console.Read();
        }
    }
}
