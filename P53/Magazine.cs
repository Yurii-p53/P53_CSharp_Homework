using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    class Magazine
    {
        public string Name { get; set; } = "";
        public int Employees { get; set; }

        public static Magazine operator +(Magazine m, int n)
        {
            return new Magazine { Name = m.Name, Employees = m.Employees + n };
        }

        public static Magazine operator -(Magazine m, int n)
        {
            return new Magazine { Name = m.Name, Employees = m.Employees - n };
        }

        public static bool operator ==(Magazine m1, Magazine m2)
        {
            return object.Equals(m1, m2);
        }

        public static bool operator !=(Magazine m1, Magazine m2)
        {
            return !(m1 == m2);
        }

        public static bool operator >(Magazine m1, Magazine m2)
        {
            return m1.Employees > m2.Employees;
        }

        public static bool operator <(Magazine m1, Magazine m2)
        {
            return m1.Employees < m2.Employees;
        }

        public override bool Equals(object? obj)
        {
            return obj is Magazine m && Employees == m.Employees;
        }

        public override int GetHashCode()
        {
            return Employees.GetHashCode();
        }

        public void Print()
        {
            Console.WriteLine($"Name: {Name}, Employees: {Employees}");
        }
    }
}