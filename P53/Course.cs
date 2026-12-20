using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    class Course
    {
        public string Name;
        public int Duration;

        public Course(string name, int duration)
        {
            Name = name;
            Duration = duration;
        }

        public override string ToString()
        {
            return $"Name: {Name}, Duration: {Duration} hours";
        }
    }

    class OnlineCourse : Course
    {
        public string Platform;

        public OnlineCourse(string name, int duration, string platform)
            : base(name, duration)
        {
            Platform = platform;
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Platform: {Platform}";
        }
    }
}