using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    class TemperatureArray
    {
        public double[] Temperatures { get; } = new double[7];

        public double this[int index]
        {
            get { return Temperatures[index]; }
            set { Temperatures[index] = value; }
        }

        public double Average()
        {
            double sum = 0;

            for (int i = 0; i < Temperatures.Length; i++)
            {
                sum += Temperatures[i];
            }

            return sum / Temperatures.Length;
        }

        public void Print()
        {
            for (int i = 0; i < Temperatures.Length; i++)
            {
                Console.WriteLine($"Day {i + 1}: {Temperatures[i]}");
            }
        }
    }
}