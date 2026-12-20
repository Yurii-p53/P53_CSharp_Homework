using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    abstract class Product
    {
        public string Name { get; set; } = "";
        public decimal Price { get; set; }

        public abstract decimal CalculateDiscount();
    }

    class Electronics : Product
    {
        public override decimal CalculateDiscount()
        {
            return Price * 10 / 100;
        }
    }

    class Furniture : Product
    {
        public override decimal CalculateDiscount()
        {
            return Price * 15 / 100;
        }
    }
}