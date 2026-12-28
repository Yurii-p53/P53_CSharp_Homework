using System;
using System.Collections;

namespace P53_CSharp
{
    public class StudentCard : IComparable
    {
        public string? Series { get; set; }
        public int Number { get; set; }

        public int CompareTo(object? obj)
        {
            if (obj == null)
                return 1;

            if (obj is not StudentCard card)
                throw new ArgumentException("Неправильний тип");

            int result = string.Compare(Series, card.Series, StringComparison.OrdinalIgnoreCase);

            if (result != 0)
                return result;

            return Number.CompareTo(card.Number);
        }

        public override string ToString()
        {
            return $"{Series} {Number}";
        }
    }

    public class Student : IComparable
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateOnly BirthDay { get; set; }
        public StudentCard? StudentCard { get; set; }

        public int CompareTo(object? obj)
        {
            if (obj == null)
                return 1;

            if (obj is not Student student)
                throw new ArgumentException("Неправильний тип");

            string name1 = LastName + FirstName;
            string name2 = student.LastName + student.FirstName;

            return name1.CompareTo(name2);
        }

        public override string ToString()
        {
            return $"{LastName,-10} {FirstName,-10} {BirthDay:d} {StudentCard}";
        }
    }

    interface IGroup : IEnumerable
    {
        void SortByName();
        void SortByDate();
        void SortByCard();
    }

    class Group : IGroup
    {
        private Student[] students =
        {
            new Student
            {
                FirstName = "Вася",
                LastName = "Пупкін",
                BirthDay = new DateOnly(2000, 5, 15),
                StudentCard = new StudentCard
                {
                    Series = "AB", Number = 123456
                }
            },
            new Student
            {
                FirstName = "Віка",
                LastName = "Фролова",
                BirthDay = new DateOnly(2000, 5, 10),
                StudentCard = new StudentCard
                {
                    Series = "AB", Number = 123455
                }
            },
            new Student
            {
                FirstName = "Ольга",
                LastName = "Степанова",
                BirthDay = new DateOnly(2001, 5, 15),
                StudentCard = new StudentCard
                {
                    Series = "AC", Number = 123456
                }
            },
            new Student
            {
                FirstName = "Петро",
                LastName = "Амосов",
                BirthDay = new DateOnly(2001, 1, 1),
                StudentCard = new StudentCard
                {
                    Series = "AC", Number = 123455
                }
            }
        };

        public IEnumerator GetEnumerator()
        {
            return students.GetEnumerator();
        }

        public void SortByName()
        {
            Array.Sort(students);
        }

        public void SortByDate()
        {
            Sort(new DateComparer());
        }

        public void SortByCard()
        {
            Sort(new StudentCardComparer());
        }

        public void Sort()
        {
            SortByName();
        }

        public void Sort(IComparer comparer)
        {
            Array.Sort(students, comparer);
        }
    }

    class DateComparer : IComparer
    {
        public int Compare(object? x, object? y)
        {
            if (x == y)
                return 0;

            if (x == null)
                return -1;

            if (y == null)
                return 1;

            if (x is Student s1 && y is Student s2)
            {
                return s1.BirthDay.CompareTo(s2.BirthDay);
            }

            throw new ArgumentException("Неправильний тип");
        }
    }

    class StudentCardComparer : IComparer
    {
        public int Compare(object? x, object? y)
        {
            if (x == y)
                return 0;

            if (x == null)
                return -1;

            if (y == null)
                return 1;

            if (x is Student s1 && y is Student s2)
            {
                return Comparer.Default.Compare(s1.StudentCard, s2.StudentCard);
            }

            throw new ArgumentException("Неправильний тип");
        }
    }
}