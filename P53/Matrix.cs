using System;

namespace P53_CSharp
{
    internal class Matrix
    {
        int[,] matrix;

        public Matrix()
        {
            matrix = new int[3, 3];
        }

        public Matrix(int rows, int columns)
        {
            matrix = new int[rows, columns];
        }

        public void input()
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write($"[{i}, {j}]: ");
                    matrix[i, j] = Int32.Parse(Console.ReadLine());
                }
            }
        }

        public void input(int[,] numbers)
        {
            matrix = numbers;
        }

        public void print()
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write(matrix[i, j] + " ");
                }

                Console.WriteLine();
            }
        }

        public void print(int row)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write(matrix[row, j] + " ");
            }

            Console.WriteLine();
        }

        public int max()
        {
            int max = matrix[0, 0];

            foreach (int number in matrix)
            {
                if (number > max)
                    max = number;
            }

            return max;
        }

        public int max(int row)
        {
            int max = matrix[row, 0];

            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                if (matrix[row, j] > max)
                    max = matrix[row, j];
            }

            return max;
        }

        public int min()
        {
            int min = matrix[0, 0];

            foreach (int number in matrix)
            {
                if (number < min)
                    min = number;
            }

            return min;
        }

        public int min(int row)
        {
            int min = matrix[row, 0];

            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                if (matrix[row, j] < min)
                    min = matrix[row, j];
            }

            return min;
        }
    }
}