using System;

namespace P53_CSharp
{
    internal class Vector
    {
        public int[] sum(int[] a, int[] b)
        {
            int length = Math.Max(a.Length, b.Length);
            int[] result = new int[length];

            for (int i = 0; i < length; i++)
            {
                int x = i < a.Length ? a[i] : 0;
                int y = i < b.Length ? b[i] : 0;

                result[i] = x + y;
            }

            return result;
        }

        public int[,] sum(int[,] a, int[,] b)
        {
            int rows = Math.Max(a.GetLength(0), b.GetLength(0));
            int columns = Math.Max(a.GetLength(1), b.GetLength(1));

            int[,] result = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    int x = getValue(a, i, j);
                    int y = getValue(b, i, j);

                    result[i, j] = x + y;
                }
            }

            return result;
        }

        public int[] minus(int[] a, int[] b)
        {
            int length = Math.Max(a.Length, b.Length);
            int[] result = new int[length];

            for (int i = 0; i < length; i++)
            {
                int x = i < a.Length ? a[i] : 0;
                int y = i < b.Length ? b[i] : 0;

                result[i] = x - y;
            }

            return result;
        }

        public int[,] minus(int[,] a, int[,] b)
        {
            int rows = Math.Max(a.GetLength(0), b.GetLength(0));
            int columns = Math.Max(a.GetLength(1), b.GetLength(1));

            int[,] result = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    int x = getValue(a, i, j);
                    int y = getValue(b, i, j);

                    result[i, j] = x - y;
                }
            }

            return result;
        }

        public int scalar(int[] a, int[] b)
        {
            int result = 0;
            int length = Math.Min(a.Length, b.Length);

            for (int i = 0; i < length; i++)
            {
                result += a[i] * b[i];
            }

            return result;
        }

        public int scalar(int[,] a, int[,] b)
        {
            int result = 0;

            int rows = Math.Min(a.GetLength(0), b.GetLength(0));
            int columns = Math.Min(a.GetLength(1), b.GetLength(1));

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    result += a[i, j] * b[i, j];
                }
            }

            return result;
        }

        private int getValue(int[,] array, int i, int j)
        {
            if (i < array.GetLength(0) && j < array.GetLength(1))
            {
                return array[i, j];
            }

            return 0;
        }

        public void print(int[] array)
        {
            foreach (int number in array)
            {
                Console.Write(number + " ");
            }

            Console.WriteLine();
        }

        public void print(int[,] array)
        {
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    Console.Write(array[i, j] + " ");
                }

                Console.WriteLine();
            }
        }
    }
}