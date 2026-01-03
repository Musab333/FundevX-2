namespace SchoolManagementSystem
{
    public class Teacher : Person
    {
        private int _classesCount;
        private decimal _baseSalary;
        private decimal _salaryPerClass;

        public Teacher(int id, string name, int age,
                       int classesCount,
                       decimal baseSalary,
                       decimal salaryPerClass)
            : base(id, name, age)
        {
            _classesCount = classesCount;
            _baseSalary = baseSalary;
            _salaryPerClass = salaryPerClass;
        }

        public override decimal CalculateAmount()
        {
            return _baseSalary + (_classesCount * _salaryPerClass);
        }

        public decimal CalculateBonus(decimal bonus)
        {
            return CalculateAmount() + bonus;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Role: Teacher");
            Console.WriteLine($"Classes Count: {_classesCount}");
        }
    }
}
