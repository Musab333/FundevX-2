//--> Assigament-1 <--
using SchoolManagementSystem;

Console.WriteLine("----> Assigament 1 <-----");
Console.Write("Enter Postive One Number: ");
try
{
    int Number= Convert.ToInt16(Console.ReadLine());

if(Number > 0)
{
    for(int i = 1; i<=Number; i++)
    {
        for (int j = 1; j <= 12; j++)
        {
            Console.WriteLine($"{j} * {i} = {i*j}");
        }
        Console.WriteLine();
    }
}
}
catch(Exception ex)
{
    Console.WriteLine($"Enter The Postive Number{ex.ToString}");
    //throw Exception("");
}

//_____________________________________________________________________________________________________________________

//--> Assigament-2 <--
Console.WriteLine("----> Assigament 2 <-----");

            List<Person> people = new List<Person>();

            Student student1 = new Student(
                id: 1,
                name: "Ahmed",
                age: 18,
                subjectsCount: 5,
                baseFee: 5000,
                feePerSubject: 300
            );

            Teacher teacher1 = new Teacher(
                id: 2,
                name: "Mr. Ali",
                age: 40,
                classesCount: 10,
                baseSalary: 8000,
                salaryPerClass: 500
            );

            people.Add(student1);
            people.Add(teacher1);

            foreach (Person person in people)
            {
                Console.WriteLine("----------------------");
                person.DisplayInfo();
                Console.WriteLine($"Final Amount: {person.CalculateAmount()}");
                if (person is Student s)
                {
                    Console.WriteLine($"Amount with Discount: {s.CalculateDiscount(500)}");
                }
                else if (person is Teacher t)
                {
                    Console.WriteLine($"Amount with Bonus: {t.CalculateBonus(1000)}");
                }
            }

            Console.ReadLine();


