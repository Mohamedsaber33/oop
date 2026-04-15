using System;

namespace Oop
{
    public class Person
    {
        private string _name;
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrEmpty(value) || value.Length > 32)
                    throw new Exception("Invalid Name: must be 1-32 characters.");
                _name = value;
            }
        }

        private int _age;
        public int Age
        {
            get { return _age; }
            set
            {
                if (value <= 0 || value > 128)
                    throw new Exception("Invalid Age: must be between 1 and 128.");
                _age = value;
            }
        }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public virtual void Print()
        {
            Console.WriteLine($"My name is {Name}, my age is {Age}");
        }
    }

    public class Student : Person
    {
        private int _year;
        public int Year
        {
            get { return _year; }
            set
            {
                if (value < 1 || value > 5)
                    throw new Exception("Invalid Year: must be between 1 and 5.");
                _year = value;
            }
        }

        private float _gpa;
        public float Gpa
        {
            get { return _gpa; }
            set
            {
                if (value < 0 || value > 4)
                    throw new Exception("Invalid GPA: must be between 0.0 and 4.0.");
                _gpa = value;
            }
        }

        public Student(string name, int age, int year, float gpa) : base(name, age)
        {
            Year = year;
            Gpa = gpa;
        }

        public override void Print()
        {
            Console.WriteLine($"My name is {Name}, my age is {Age}, my year is {Year}, and my GPA is {Gpa:F2}");
        }
    }

    public class Staff : Person
    {
        private double _salary;
        public double Salary
        {
            get { return _salary; }
            set
            {
                if (value < 0 || value > 120000)
                    throw new Exception("Invalid Salary: must be between 0 and 120,000.");
                _salary = value;
            }
        }

        private int _joinYear;
        public int JoinYear
        {
            get { return _joinYear; }
            set
            {
                // Staff must be at least 21 years old when joining
                int currentYear = DateTime.Now.Year;
                int earliestJoinYear = currentYear - Age + 21;
                if (value < earliestJoinYear || value > currentYear)
                    throw new Exception($"Invalid JoinYear: staff must be at least 21 at time of joining. Earliest valid year: {earliestJoinYear}.");
                _joinYear = value;
            }
        }

        public Staff(string name, int age, double salary, int joinYear) : base(name, age)
        {
            Salary = salary;
            JoinYear = joinYear;
        }

        public override void Print()
        {
            Console.WriteLine($"My name is {Name}, my age is {Age}, I joined in {JoinYear}, and my salary is {Salary:C}");
        }
    }

    public class Database
    {
        private int _currentIndex = 0;
        public Person[] People = new Person[50];

        public void AddPerson(Person person)
        {
            if (_currentIndex >= People.Length)
                throw new Exception("Database is full.");
            People[_currentIndex++] = person;
        }

        public void PrintAll()
        {
            bool any = false;
            foreach (var person in People)
            {
                if (person != null)
                {
                    person.Print();
                    any = true;
                }
            }
            if (!any)
                Console.WriteLine("No records found.");
        }
    }

    public class Program
    {
        private static void Main()
        {
            var database = new Database();

            while (true)
            {
                Console.WriteLine("\n1. Add Student");
                Console.WriteLine("2. Add Staff");
                Console.WriteLine("3. Add Person");
                Console.WriteLine("4. Print All");
                Console.WriteLine("5. Exit");
                Console.Write("Option: ");

                if (!int.TryParse(Console.ReadLine(), out int option))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }

                switch (option)
                {
                    case 1:
                        try
                        {
                            Console.Write("Name: ");
                            var name = Console.ReadLine();
                            Console.Write("Age: ");
                            var age = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Year (1-5): ");
                            var year = Convert.ToInt32(Console.ReadLine());
                            Console.Write("GPA (0.0-4.0): ");
                            var gpa = Convert.ToSingle(Console.ReadLine());
                            database.AddPerson(new Student(name, age, year, gpa));
                            Console.WriteLine("Student added successfully.");
                        }
                        catch (Exception e) { Console.WriteLine($"Error: {e.Message}"); }
                        break;

                    case 2:
                        try
                        {
                            Console.Write("Name: ");
                            var name = Console.ReadLine();
                            Console.Write("Age: ");
                            var age = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Salary (0-120000): ");
                            var salary = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Join Year: ");
                            var joinYear = Convert.ToInt32(Console.ReadLine());
                            database.AddPerson(new Staff(name, age, salary, joinYear));
                            Console.WriteLine("Staff added successfully.");
                        }
                        catch (Exception e) { Console.WriteLine($"Error: {e.Message}"); }
                        break;

                    case 3:
                        try
                        {
                            Console.Write("Name: ");
                            var name = Console.ReadLine();
                            Console.Write("Age: ");
                            var age = Convert.ToInt32(Console.ReadLine());
                            database.AddPerson(new Person(name, age));
                            Console.WriteLine("Person added successfully.");
                        }
                        catch (Exception e) { Console.WriteLine($"Error: {e.Message}"); }
                        break;

                    case 4:
                        database.PrintAll();
                        break;

                    case 5:
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }
}
