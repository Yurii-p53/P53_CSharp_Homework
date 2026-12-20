using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    abstract class Document
    {
        public abstract void Print();
    }

    class Report : Document
    {
        public string Title { get; set; } = "";

        public override void Print()
        {
            Console.WriteLine($"Report: {Title}");
        }
    }

    class Invoice : Document
    {
        public string Number { get; set; } = "";
        public decimal Amount { get; set; }

        public override void Print()
        {
            if (string.IsNullOrWhiteSpace(Number) || Amount <= 0)
            {
                throw new InvoiceException("Invalid invoice data");
            }

            Console.WriteLine($"Num: {Number}, Amount: {Amount}");
        }
    }

    class InvoiceException : Exception
    {
        public InvoiceException(string message) : base(message)
        {
        }
    }
}