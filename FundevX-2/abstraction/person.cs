using System;

namespace SchoolManagementSystem
{
    public abstract class Person
    {
        public int Id { get; }
        public string Name { get; }
        public int Age { get; }

        protected Person(int id, string name, int age)
        {
            Id = id;
            Name = name;
            Age = age;
        }
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Age: {Age}");
        }
        public abstract decimal CalculateAmount();
    }
}
