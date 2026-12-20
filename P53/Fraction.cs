using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    class Fraction
    {
        int denominator = 1;

        public int Numerator { get; set; }

        public int Denominator
        {
            get { return denominator; }
            set
            {
                if (value == 0)
                {
                    throw new DivideByZeroException();
                }

                denominator = value;
            }
        }

        public Fraction(int numerator, int denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
            Reduce();
        }

        public void Reduce()
        {
            long a = Math.Abs((long)Numerator);
            long b = Math.Abs((long)Denominator);

            while (b != 0)
            {
                long temp = b;
                b = a % b;
                a = temp;
            }

            if (Denominator < 0)
            {
                a = -a;
            }

            Numerator = checked((int)(Numerator / a));
            Denominator = checked((int)(Denominator / a));
        }

        public static Fraction operator +(Fraction f1, Fraction f2)
        {
            return new Fraction(
                f1.Numerator * f2.Denominator +
                f2.Numerator * f1.Denominator,
                f1.Denominator * f2.Denominator);
        }

        public static Fraction operator -(Fraction f1, Fraction f2)
        {
            return new Fraction(
                f1.Numerator * f2.Denominator -
                f2.Numerator * f1.Denominator,
                f1.Denominator * f2.Denominator);
        }

        public static Fraction operator *(Fraction f1, Fraction f2)
        {
            return new Fraction(
                f1.Numerator * f2.Numerator,
                f1.Denominator * f2.Denominator);
        }

        public static Fraction operator /(Fraction f1, Fraction f2)
        {
            return new Fraction(
                f1.Numerator * f2.Denominator,
                f1.Denominator * f2.Numerator);
        }

        public static bool operator ==(Fraction f1, Fraction f2)
        {
            return object.Equals(f1, f2);
        }

        public static bool operator !=(Fraction f1, Fraction f2)
        {
            return !(f1 == f2);
        }

        public override bool Equals(object? obj)
        {
            return obj is Fraction f &&
                (long)Numerator * f.Denominator ==
                (long)Denominator * f.Numerator;
        }

        public override int GetHashCode()
        {
            return ((double)Numerator / Denominator).GetHashCode();
        }

        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }
    }
}