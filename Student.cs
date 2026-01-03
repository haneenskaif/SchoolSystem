
namespace SchoolSystem
{ 
class Student : Person  
{
    public int SubjectsCount { get; set; }

    public Student(int id, string name, int age, int subjectsCount)
        : base(id, name, age)   
    {
        SubjectsCount = subjectsCount;
    }

    public override decimal CalculateAmount()
    {
        return SubjectsCount * 30; 
    }
}
}

