

namespace SchoolSystem
{
    class Teacher : Person
    {
        public int SessionsCount { get; set; }

        public Teacher(int id, string name, int age, int sessionsCount)
            : base(id, name, age)
        {
            SessionsCount = sessionsCount;
        }

        public override decimal CalculateAmount()
        {
            return SessionsCount * 50; 
        }
    }
}
