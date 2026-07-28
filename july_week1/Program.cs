using System;

namespace july_week1
{
    // Exercise 1 and Exercise 2:
    // Classes, objects, constructor and methods
    class Car
    {
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

        // Constructor
        public Car(string make, string model, int year)
        {
            Make = make;
            Model = model;
            Year = year;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"This car is a {Year} {Make} {Model}.");
        }

        public void StartEngine()
        {
            Console.WriteLine("Engine started.");
        }
    }

    // Exercise 3:
    // Book class with properties and a method
    class Book
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int Pages { get; set; }

        public void Read()
        {
            Console.WriteLine($"Reading '{Title}' by {Author}.");
        }
    }

    // Exercise 4:
    // Person class with default constructor values
    class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }

        public Person()
        {
            FirstName = "Moiz";
            LastName = "Farooq";
            Age = 21;
        }
    }

    // Activity 5:
    // Method overloading
    class Calculator
    {
        public int Add(int number1, int number2)
        {
            return number1 + number2;
        }

        public int Add(int number1, int number2, int number3)
        {
            return number1 + number2 + number3;
        }

        public int Add(
            int number1,
            int number2,
            int number3,
            int number4)
        {
            return number1 + number2 + number3 + number4;
        }
    }

    // Exercise 6:
    // Static members
    class Counter
    {
        public static int Count = 0;

        public void Increment()
        {
            Count++;
        }

        public static int GetCount()
        {
            return Count;
        }
    }

    // Bonus Challenge:
    // First class in the library system
    class LibraryBook
    {
        public string Title { get; set; }
        public bool IsBorrowed { get; set; }

        public LibraryBook(string title)
        {
            Title = title;
            IsBorrowed = false;
        }
    }

    // Bonus Challenge:
    // Second class in the library system
    class LibraryMember
    {
        public string Name { get; set; }

        public LibraryMember(string name)
        {
            Name = name;
        }

        public void BorrowBook(LibraryBook book)
        {
            if (book.IsBorrowed == false)
            {
                book.IsBorrowed = true;

                Console.WriteLine(
                    $"{Name} borrowed '{book.Title}'."
                );
            }
            else
            {
                Console.WriteLine(
                    $"'{book.Title}' has already been borrowed."
                );
            }
        }

        public void ReturnBook(LibraryBook book)
        {
            if (book.IsBorrowed == true)
            {
                book.IsBorrowed = false;

                Console.WriteLine(
                    $"{Name} returned '{book.Title}'."
                );
            }
            else
            {
                Console.WriteLine(
                    $"'{book.Title}' was not borrowed."
                );
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Exercise 1 and Exercise 2
            Console.WriteLine("EXERCISE 1 AND 2: CAR");
            Console.WriteLine("---------------------");

            Car myCar = new Car(
                "Toyota",
                "Mark X",
                2008
            );

            myCar.DisplayInfo();
            myCar.StartEngine();

            Console.WriteLine();

            // Exercise 3
            Console.WriteLine("EXERCISE 3: BOOK");
            Console.WriteLine("----------------");

            Book myBook = new Book();

            myBook.Title = "The Hobbit";
            myBook.Author = "J.R.R. Tolkien";
            myBook.Pages = 310;

            myBook.Read();

            Console.WriteLine(
                $"Number of pages: {myBook.Pages}"
            );

            Console.WriteLine();

            // Exercise 4
            Console.WriteLine("EXERCISE 4: PERSON");
            Console.WriteLine("------------------");

            Person person1 = new Person();

            Console.WriteLine(
                $"Name: {person1.FirstName} {person1.LastName}"
            );

            Console.WriteLine(
                $"Age: {person1.Age}"
            );

            Console.WriteLine();

            // Activity 5
            Console.WriteLine("ACTIVITY 5: METHOD OVERLOADING");
            Console.WriteLine("------------------------------");

            Calculator calculator = new Calculator();

            Console.WriteLine(
                $"Two numbers: {calculator.Add(5, 3)}"
            );

            Console.WriteLine(
                $"Three numbers: {calculator.Add(5, 3, 2)}"
            );

            Console.WriteLine(
                $"Four numbers: {calculator.Add(5, 3, 2, 10)}"
            );

            Console.WriteLine();

            // Exercise 6
            Console.WriteLine("EXERCISE 6: STATIC MEMBERS");
            Console.WriteLine("--------------------------");

            Counter counter1 = new Counter();
            Counter counter2 = new Counter();

            counter1.Increment();
            counter1.Increment();
            counter2.Increment();

            Console.WriteLine(
                $"Current count: {Counter.GetCount()}"
            );

            Console.WriteLine();

            // Bonus Challenge
            Console.WriteLine("BONUS: LIBRARY SYSTEM");
            Console.WriteLine("---------------------");

            LibraryBook libraryBook =
                new LibraryBook("The Hobbit");

            LibraryMember member =
                new LibraryMember("Moiz");

            member.BorrowBook(libraryBook);
            member.BorrowBook(libraryBook);
            member.ReturnBook(libraryBook);
            member.BorrowBook(libraryBook);

            Console.WriteLine();

            Console.WriteLine(
                "All lab exercises have been completed."
            );
        }
    }
}