namespace SchoolSystem   
{
    class Program
    {
        static void Main(string[] args)
        {
            Student s = new Student(1, "Ali", 16, 5);
            Teacher t = new Teacher(2, "Omar", 35, 10);

            Console.WriteLine(s.CalculateAmount());
            Console.WriteLine(t.CalculateAmount());

            Console.ReadKey();
        }
    }
}