namespace SchoolManagementSystem
{
    public class Student : Person
    {
        private int _subjectsCount;
        private decimal _baseFee;
        private decimal _feePerSubject;

        public Student(int id, string name, int age,
                       int subjectsCount,
                       decimal baseFee,
                       decimal feePerSubject)
            : base(id, name, age)
        {
            _subjectsCount = subjectsCount;
            _baseFee = baseFee;
            _feePerSubject = feePerSubject;
        }


        public override decimal CalculateAmount()
        {
            return _baseFee + (_subjectsCount * _feePerSubject);
        }

        public decimal CalculateDiscount(decimal discount)
        {
            return CalculateAmount() - discount;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Role: Student");
            Console.WriteLine($"Subjects Count: {_subjectsCount}");
        }
    }
}
