using System;

namespace P53_CSharp
{
    internal class BankAccount
    {
        decimal balance;
        bool opened = false;

        public void open(decimal balance)
        {
            if (opened)
                throw new Exception("вже відкрито");

            if (balance < 0)
                throw new Exception("невірний баланс");

            this.balance = balance;
            opened = true;
        }

        public void add(decimal sum)
        {
            if (!opened)
                throw new Exception("рахунок закрито");

            if (sum <= 0)
                throw new Exception("невірна сума");

            balance += sum;
        }

        public void minus(decimal sum)
        {
            if (!opened)
                throw new Exception("рахунок закрито");

            if (sum <= 0)
                throw new Exception("невірна сума");

            if (sum > balance)
                throw new Exception("мало коштів");

            balance -= sum;
        }

        public void print()
        {
            Console.WriteLine($"баланс: {balance} грн");
        }
    }
}