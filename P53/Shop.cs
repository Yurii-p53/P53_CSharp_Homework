using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    class Shop
    {
        public string Name { get; set; } = "";
        public double Area { get; set; }

        public static Shop operator +(Shop s, double n)
        {
            return new Shop { Name = s.Name, Area = s.Area + n };
        }

        public static Shop operator -(Shop s, double n)
        {
            return new Shop { Name = s.Name, Area = s.Area - n };
        }

        public static bool operator ==(Shop s1, Shop s2)
        {
            return object.Equals(s1, s2);
        }

        public static bool operator !=(Shop s1, Shop s2)
        {
            return !(s1 == s2);
        }

        public static bool operator >(Shop s1, Shop s2)
        {
            return s1.Area > s2.Area;
        }

        public static bool operator <(Shop s1, Shop s2)
        {
            return s1.Area < s2.Area;
        }

        public override bool Equals(object? obj)
        {
            return obj is Shop s && Area == s.Area;
        }

        public override int GetHashCode()
        {
            return Area.GetHashCode();
        }

        public void Print()
        {
            Console.WriteLine($"Name: {Name}, Area: {Area}");
        }
    }
}