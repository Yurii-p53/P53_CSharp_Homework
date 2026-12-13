using System;

namespace P53_CSharp
{
    internal class Passport
    {
        string num;
        string name;
        DateOnly birth;
        DateOnly date;

        public Passport(string num, string name,
            DateOnly birth, DateOnly date)
        {
            if (string.IsNullOrWhiteSpace(num))
                throw new Exception("невірний номер");

            foreach (char item in num)
            {
                if (!char.IsLetterOrDigit(item))
                    throw new Exception("невірний номер");
            }

            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("невірне піб");

            if (birth > date)
                throw new Exception("невірна дата нар.");

            if (date > DateOnly.FromDateTime(DateTime.Now))
                throw new Exception("невірна дата");

            this.num = num;
            this.name = name;
            this.birth = birth;
            this.date = date;
        }

        public void print()
        {
            Console.WriteLine($"номер: {num}");
            Console.WriteLine($"піб: {name}");
            Console.WriteLine($"дата нар.: {birth}");
            Console.WriteLine($"видано: {date}");
        }
    }
}