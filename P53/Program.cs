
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




            //1
            try
            {
                Console.WriteLine("2 - bin, 8 - oct, 10 - dec, 16 - hex");

                Console.Write("з: ");
                int a = Int32.Parse(Console.ReadLine());

                Console.Write("в: ");
                int b = Int32.Parse(Console.ReadLine());

                Console.Write("число: ");
                string num = Console.ReadLine();

                bool minus = num.StartsWith("-");

                if (minus)
                    num = num.Substring(1);

                long res = Convert.ToInt64(num, a);

                if (res < 0)
                    throw new OverflowException();

                if (minus)
                    res = -res;

                if (res > Int32.MaxValue || res < Int32.MinValue)
                    throw new OverflowException();

                string result = Convert.ToString(Math.Abs(res), b);

                if (res < 0)
                    result = "-" + result;

                Console.WriteLine($"res: {result}");
            }
            catch (OverflowException)
            {
                Console.WriteLine("за межами int");
            }
            catch (Exception)
            {
                Console.WriteLine("error");
            }



            // 2
            Console.Write("слово: ");
            string num = Console.ReadLine().ToLower();

            switch (num)
            {
                case "zero":
                    Console.WriteLine(0);
                    break;
                case "one":
                    Console.WriteLine(1);
                    break;
                case "two":
                    Console.WriteLine(2);
                    break;
                case "three":
                    Console.WriteLine(3);
                    break;
                case "four":
                    Console.WriteLine(4);
                    break;
                case "five":
                    Console.WriteLine(5);
                    break;
                case "six":
                    Console.WriteLine(6);
                    break;
                case "seven":
                    Console.WriteLine(7);
                    break;
                case "eight":
                    Console.WriteLine(8);
                    break;
                case "nine":
                    Console.WriteLine(9);
                    break;
                default:
                    Console.WriteLine("error");
                    break;
            }

            // 3

            try
            {
                Passport passport = new Passport(
                    "AB123456",
                    "Садовий Юрій",
                    new DateOnly(2000, 5, 15),
                    new DateOnly(2025, 10, 20));

                passport.print();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }




            // 4

            try
            {
                Console.Write("вираз: ");
                string s = Console.ReadLine();

                string[] op = { "<=", ">=", "==", "!=", "<", ">" };
                string oper = "";

                foreach (string item in op)
                {
                    if (s.Contains(item))
                    {
                        oper = item;
                        break;
                    }
                }

                if (oper == "")
                    throw new Exception("невірний оператор");

                string[] parts = s.Split(oper, StringSplitOptions.None);

                if (parts.Length != 2)
                    throw new Exception("невірний вираз");

                int a = Int32.Parse(parts[0]);
                int b = Int32.Parse(parts[1]);

                bool res = false;

                switch (oper)
                {
                    case "<":
                        res = a < b;
                        break;
                    case ">":
                        res = a > b;
                        break;
                    case "<=":
                        res = a <= b;
                        break;
                    case ">=":
                        res = a >= b;
                        break;
                    case "==":
                        res = a == b;
                        break;
                    case "!=":
                        res = a != b;
                        break;
                }

                Console.WriteLine(res.ToString().ToLower());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"error: {ex.Message}");
            }



            // 5

            try
            {
                BankAccount acc = new BankAccount();

                acc.open(1000);
                acc.print();

                acc.add(500);
                acc.print();

                acc.minus(300);
                acc.print();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"error: {ex.Message}");
            }























            // 1



            //Vector vector = new Vector();

            //int[] a = { 1, 2, 3 };
            //int[] b = { 4, 5 };

            //Console.WriteLine("Одновим вектори:");

            //Console.WriteLine("+:");
            //vector.print(vector.sum(a, b));

            //Console.WriteLine("-:");
            //vector.print(vector.minus(a, b));

            //Console.WriteLine($"Скалярний добуток: {vector.scalar(a, b)}");

            //int[,] c = { { 1, 2 }, { 3, 4 } };
            //int[,] d = { { 5, 6 }, { 7, 8 } };

            //Console.WriteLine("Двовимірні вектори:");

            //Console.WriteLine("+:");
            //vector.print(vector.sum(c, d));

            //Console.WriteLine("-:");
            //vector.print(vector.minus(c, d));

            //Console.WriteLine($"Скалярний добуток: {vector.scalar(c, d)}");








            // 2

            //Matrix matrix = new Matrix(2, 3);

            //matrix.input();

            //Console.WriteLine("Матриця:");
            //matrix.print();

            //Console.WriteLine($"Max: {matrix.max()}");
            //Console.WriteLine($"Min: {matrix.min()}");

            //Console.WriteLine("Перший рядок:");
            //matrix.print(0);

            //Console.WriteLine($"Max: {matrix.max(0)}");
            //Console.WriteLine($"Min: {matrix.min(0)}");











            // 1

            //int a = int.Parse(Console.ReadLine());

            //if (a >= 1 && a <= 100)
            //{
            //    if (a % 3 == 0 && a % 5 == 0)
            //    {
            //        Console.WriteLine("Fizz Buzz");
            //    }
            //    else if (a % 3 == 0)
            //    {
            //        Console.WriteLine("Fizz");
            //    }
            //    else if (a % 5 == 0)
            //    {
            //        Console.WriteLine("Buzz");
            //    }
            //    else
            //    {
            //        Console.WriteLine(a);
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Ошибка");
            //}

            //// 2 

            //double b = double.Parse(Console.ReadLine());
            //double c = double.Parse(Console.ReadLine());

            //Console.WriteLine(b * c / 100);

            //// 3

            //int d = int.Parse(Console.ReadLine());
            //int e = int.Parse(Console.ReadLine());
            //int f = int.Parse(Console.ReadLine());
            //int g = int.Parse(Console.ReadLine());

            //int num = d * 1000 + e * 100 + f * 10 + g;

            //Console.WriteLine(num);

            //// 4

            //int h = int.Parse(Console.ReadLine());

            //if (h >= 100000 && h <= 999999)
            //{
            //    int x = int.Parse(Console.ReadLine());
            //    int y = int.Parse(Console.ReadLine());

            //    if (x >= 1 && x <= 6 && y >= 1 && y <= 6)
            //    {
            //        int[] arr = new int[6];

            //        for (int i = 5; i >= 0; i--)
            //        {
            //            arr[i] = h % 10;
            //            h /= 10;
            //        }

            //        int t = arr[x - 1];
            //        arr[x - 1] = arr[y - 1];
            //        arr[y - 1] = t;

            //        for (int i = 0; i < 6; i++)
            //        {
            //            Console.Write(arr[i]);
            //        }

            //        Console.WriteLine();
            //    }
            //    else
            //    {
            //        Console.WriteLine("Ошибка");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Ошибка");
            //}

            //// 5

            //string s = Console.ReadLine();

            //DateTime date = DateTime.ParseExact(s, "dd.MM.yyyy", null);

            //string season = "";

            //if (date.Month == 12 || date.Month == 1 || date.Month == 2)
            //{
            //    season = "Winter";
            //}
            //else if (date.Month >= 3 && date.Month <= 5)
            //{
            //    season = "Spring";
            //}
            //else if (date.Month >= 6 && date.Month <= 8)
            //{
            //    season = "Summer";
            //}
            //else
            //{
            //    season = "Autumn";
            //}

            //Console.WriteLine(season + " " + date.DayOfWeek);

            //// 6

            //Console.WriteLine("1 - fahrenheit to celsius");
            //Console.WriteLine("2 - celsius to fahrenheit");

            //int choice = int.Parse(Console.ReadLine());
            //double temp = double.Parse(Console.ReadLine());

            //switch (choice)
            //{
            //    case 1:
            //        temp = (temp - 32) * 5 / 9;
            //        Console.WriteLine(temp);
            //        break;

            //    case 2:
            //        temp = temp * 9 / 5 + 32;
            //        Console.WriteLine(temp);
            //        break;

            //    default:
            //        Console.WriteLine("Ошибка");
            //        break;
            //}

            //// 7

            //int n1 = int.Parse(Console.ReadLine());
            //int n2 = int.Parse(Console.ReadLine());

            //if (n1 > n2)
            //{
            //    int t = n1;
            //    n1 = n2;
            //    n2 = t;
            //}

            //for (int i = n1; i <= n2; i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        Console.Write(i + " ");
            //    }
            //}

            //Console.WriteLine();

            //// 8

            //int arm = int.Parse(Console.ReadLine());

            //int tempArm = arm;
            //int count = 0;
            //int sum = 0;

            //while (tempArm > 0)
            //{
            //    count++;
            //    tempArm /= 10;
            //}

            //tempArm = arm;

            //while (tempArm > 0)
            //{
            //    int digit = tempArm % 10;
            //    int power = 1;

            //    for (int i = 0; i < count; i++)
            //    {
            //        power *= digit;
            //    }

            //    sum += power;
            //    tempArm /= 10;
            //}

            //if (sum == arm && arm >= 0)
            //{
            //    Console.WriteLine("Число Армстронга");
            //}
            //else
            //{
            //    Console.WriteLine("Не число Армстронга");
            //}

            //// 9

            //int perfect = int.Parse(Console.ReadLine());

            //int sumDiv = 0;

            //for (int i = 1; i < perfect; i++)
            //{
            //    if (perfect % i == 0)
            //    {
            //        sumDiv += i;
            //    }
            //}

            //if (sumDiv == perfect && perfect > 1)
            //{
            //    Console.WriteLine("Досконале число");
            //}
            //else
            //{
            //    Console.WriteLine("Не досконале число");
            //}






















            //Random rnd = new Random();

            //// 1 //

            //int[] A = new int[5];
            //double[,] B = new double[3, 4];

            //for (int i = 0; i < A.Length; i++)
            //{
            //    A[i] = int.Parse(Console.ReadLine());
            //}

            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        B[i, j] = rnd.Next(0, 101) / 10.0;
            //    }
            //}

            //foreach (int item in A)
            //{
            //    Console.Write(item + " ");
            //}
            //Console.WriteLine();

            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        Console.Write(B[i, j] + "\t");
            //    }
            //    Console.WriteLine();
            //}

            //double max = A[0];
            //double min = A[0];
            //double sum = 0;
            //double prod = 1;
            //int even = 0;
            //double oddColumns = 0;

            //foreach (int item in A)
            //{
            //    if (item > max) max = item;
            //    if (item < min) min = item;

            //    sum += item;
            //    prod *= item;

            //    if (item % 2 == 0)
            //    {
            //        even += item;
            //    }
            //}

            //for (int i = 0; i < B.GetLength(0); i++)
            //{
            //    for (int j = 0; j < B.GetLength(1); j++)
            //    {
            //        if (B[i, j] > max) max = B[i, j];
            //        if (B[i, j] < min) min = B[i, j];

            //        sum += B[i, j];
            //        prod *= B[i, j];

            //        if (j % 2 == 0)
            //        {
            //            oddColumns += B[i, j];
            //        }
            //    }
            //}

            //Console.WriteLine("Max: " + max);
            //Console.WriteLine("Min: " + min);
            //Console.WriteLine("Sum: " + sum);
            //Console.WriteLine("Prod: " + prod);
            //Console.WriteLine("Even A: " + even);
            //Console.WriteLine("Odd columns B: " + oddColumns);

            //// 2 //

            //int[,] arr = new int[5, 5];

            //int minIndex = 0;
            //int maxIndex = 0;

            //for (int i = 0; i < 5; i++)
            //{
            //    for (int j = 0; j < 5; j++)
            //    {
            //        arr[i, j] = rnd.Next(-100, 101);
            //        Console.Write(arr[i, j] + "\t");

            //        int index = i * 5 + j;

            //        if (arr[i, j] < arr[minIndex / 5, minIndex % 5])
            //        {
            //            minIndex = index;
            //        }

            //        if (arr[i, j] > arr[maxIndex / 5, maxIndex % 5])
            //        {
            //            maxIndex = index;
            //        }
            //    }
            //    Console.WriteLine();
            //}

            //int start = minIndex;
            //int end = maxIndex;

            //if (start > end)
            //{
            //    int t = start;
            //    start = end;
            //    end = t;
            //}

            //int sumBetween = 0;

            //for (int i = start + 1; i < end; i++)
            //{
            //    sumBetween += arr[i / 5, i % 5];
            //}

            //Console.WriteLine("Sum: " + sumBetween);

            //// 3 //

            //string s = Console.ReadLine();

            //int shift = 3;
            //string encrypted = "";

            //for (int i = 0; i < s.Length; i++)
            //{
            //    char ch = s[i];

            //    if (ch >= 'a' && ch <= 'z')
            //    {
            //        ch = (char)('a' + (ch - 'a' + shift) % 26);
            //    }
            //    else if (ch >= 'A' && ch <= 'Z')
            //    {
            //        ch = (char)('A' + (ch - 'A' + shift) % 26);
            //    }

            //    encrypted += ch;
            //}

            //Console.WriteLine(encrypted);

            //string decrypted = "";

            //for (int i = 0; i < encrypted.Length; i++)
            //{
            //    char ch = encrypted[i];

            //    if (ch >= 'a' && ch <= 'z')
            //    {
            //        ch = (char)('a' + (ch - 'a' - shift + 26) % 26);
            //    }
            //    else if (ch >= 'A' && ch <= 'Z')
            //    {
            //        ch = (char)('A' + (ch - 'A' - shift + 26) % 26);
            //    }

            //    decrypted += ch;
            //}

            //Console.WriteLine(decrypted);

            //// 4 //

            //int[,] M1 = new int[2, 2];
            //int[,] M2 = new int[2, 2];

            //for (int i = 0; i < 2; i++)
            //{
            //    for (int j = 0; j < 2; j++)
            //    {
            //        M1[i, j] = int.Parse(Console.ReadLine());
            //    }
            //}

            //for (int i = 0; i < 2; i++)
            //{
            //    for (int j = 0; j < 2; j++)
            //    {
            //        M2[i, j] = int.Parse(Console.ReadLine());
            //    }
            //}

            //int num = int.Parse(Console.ReadLine());

            //for (int i = 0; i < 2; i++)
            //{
            //    for (int j = 0; j < 2; j++)
            //    {
            //        Console.Write(M1[i, j] * num + "\t");
            //    }
            //    Console.WriteLine();
            //}

            //for (int i = 0; i < 2; i++)
            //{
            //    for (int j = 0; j < 2; j++)
            //    {
            //        Console.Write((M1[i, j] + M2[i, j]) + "\t");
            //    }
            //    Console.WriteLine();
            //}

            //for (int i = 0; i < 2; i++)
            //{
            //    for (int j = 0; j < 2; j++)
            //    {
            //        int res = 0;

            //        for (int k = 0; k < 2; k++)
            //        {
            //            res += M1[i, k] * M2[k, j];
            //        }

            //        Console.Write(res + "\t");
            //    }
            //    Console.WriteLine();
            //}

            //// 5 //

            //string expression = Console.ReadLine();
            //expression = expression.Replace(" ", "");

            //int answer = 0;
            //int number = 0;
            //int sign = 1;

            //for (int i = 0; i < expression.Length; i++)
            //{
            //    if (expression[i] >= '0' && expression[i] <= '9')
            //    {
            //        number = number * 10 + (expression[i] - '0');
            //    }
            //    else
            //    {
            //        answer += number * sign;
            //        number = 0;

            //        if (expression[i] == '+')
            //        {
            //            sign = 1;
            //        }
            //        else if (expression[i] == '-')
            //        {
            //            sign = -1;
            //        }
            //    }
            //}

            //answer += number * sign;

            //Console.WriteLine(answer);

            //// 6 //

            //string sentence = Console.ReadLine();

            //bool first = true;

            //for (int i = 0; i < sentence.Length; i++)
            //{
            //    if (first && sentence[i] != ' ')
            //    {
            //        sentence = sentence.Substring(0, i) +
            //            char.ToUpper(sentence[i]) +
            //            sentence.Substring(i + 1);

            //        first = false;
            //    }

            //    if (sentence[i] == '.' || sentence[i] == '!' || sentence[i] == '?')
            //    {
            //        first = true;
            //    }
            //}

            //Console.WriteLine(sentence);

            //// 7 //

            //string text = Console.ReadLine();

            //string word = "";
            //string newText = "";
            //int count = 0;

            //for (int i = 0; i < text.Length; i++)
            //{
            //    if (char.IsLetter(text[i]))
            //    {
            //        word += text[i];
            //    }
            //    else
            //    {
            //        if (word.ToLower() == "die")
            //        {
            //            newText += "***";
            //            count++;
            //        }
            //        else
            //        {
            //            newText += word;
            //        }

            //        word = "";
            //        newText += text[i];
            //    }
            //}

            //if (word.ToLower() == "die")
            //{
            //    newText += "***";
            //    count++;
            //}
            //else
            //{
            //    newText += word;
            //}

            //Console.WriteLine(newText);
            //Console.WriteLine(count + " замен слова die");








            Console.Read();
        }
    }
}
