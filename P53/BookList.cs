using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    class BookList
    {
        List<string> books = new List<string>();

        public int Count
        {
            get { return books.Count; }
        }

        public string this[int index]
        {
            get { return books[index]; }
            set { books[index] = value; }
        }

        public static BookList operator +(BookList b, string name)
        {
            b.books.Add(name);
            return b;
        }

        public static BookList operator -(BookList b, string name)
        {
            b.books.Remove(name);
            return b;
        }

        public bool Contains(string name)
        {
            return books.Contains(name);
        }

        public void Print()
        {
            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i]}");
            }
        }
    }
}