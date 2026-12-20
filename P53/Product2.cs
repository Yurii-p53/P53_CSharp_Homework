using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    class Product2
    {
        int quantity;
        decimal price;

        public string Name { get; set; } = "";

        public int Quantity
        {
            get { return quantity; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Invalid quantity");
                }

                quantity = value;
            }
        }

        public decimal Price
        {
            get { return price; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Invalid price");
                }

                price = value;
            }
        }

        public static Product2 operator +(Product2 p, int n)
        {
            return new Product2
            {
                Name = p.Name,
                Price = p.Price,
                Quantity = p.Quantity + n
            };
        }

        public static Product2 operator -(Product2 p, int n)
        {
            return new Product2
            {
                Name = p.Name,
                Price = p.Price,
                Quantity = p.Quantity - n
            };
        }

        public static bool operator ==(Product2 p1, Product2 p2)
        {
            return object.Equals(p1, p2);
        }

        public static bool operator !=(Product2 p1, Product2 p2)
        {
            return !(p1 == p2);
        }

        public static bool operator >(Product2 p1, Product2 p2)
        {
            return p1.Quantity > p2.Quantity;
        }

        public static bool operator <(Product2 p1, Product2 p2)
        {
            return p1.Quantity < p2.Quantity;
        }

        public override bool Equals(object? obj)
        {
            return obj is Product2 p && Price == p.Price;
        }

        public override int GetHashCode()
        {
            return Price.GetHashCode();
        }

        public void Print()
        {
            Console.WriteLine($"Name: {Name}, Quantity: {Quantity}, Price: {Price}");
        }
    }
}