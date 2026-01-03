

namespace SchoolSystem
{
    abstract class Person
    {
        public int Id { get; }
        public string Name { get; }
        public int Age { get; }

        protected Person(int id, string name, int age)
        {

            if (Id <= 0)
                throw new ArgumentException("Id must be positive.");
            if (string.IsNullOrWhiteSpace(Name))
                throw new ArgumentException("Name is required.");
            if (Age <= 0) 
                throw new ArgumentException("Age must be positive.");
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
