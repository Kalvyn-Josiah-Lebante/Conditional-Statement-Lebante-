using System;

class Program
{
    static void Main(string[] args)
    {

        //1
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        if (number % 2 == 0)
        {
            Console.WriteLine($"The number {number} is even.");
        }


        //2
        Console.Write("Enter a number: ");
        int number2 = Convert.ToInt32(Console.ReadLine());

        if (number2 > 0)
        {
            Console.WriteLine($"The number {number2} is positive.");
        }
        else
        {
            Console.WriteLine($"The number {number2} is negative.");
        }


        //3
        Console.Write("Enter age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter monthly income: ");
        double income = Convert.ToDouble(Console.ReadLine());

        if (age >= 25 && age <= 35 && income > 50000)
        {
            Console.WriteLine("Category: Young Professional");
        }
        else if (age >= 36 && age <= 55 && income > 70000)
        {
            Console.WriteLine("Category: Middle-Aged Professional");
        }
        else if (age >= 56 && income < 30000)
        {
            Console.WriteLine("Category: Senior Citizen");
        }
        else
        {
            Console.WriteLine("Category: Other");
        }

        //4
        Console.Write("Enter exam score: ");
        int score = Convert.ToInt32(Console.ReadLine());

        string result = (score >= 50) ? "Passed" : "Failed";

        Console.WriteLine(result);

        //5
        Console.Write("Enter radius of the circle: ");
        double radius = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Choose an option:");
        Console.WriteLine("A - Compute Area");
        Console.WriteLine("P - Compute Perimeter");
        Console.WriteLine("X - Exit");

        char choice = Convert.ToChar(Console.ReadLine()));

        if (choice == 'A')
        {
            double area = Math.PI * radius * radius;
            Console.WriteLine($"Area of the circle: {area:F2}");
        }
        else if (choice == 'P')
        {
            double perimeter = 2 * Math.PI * radius;
            Console.WriteLine($"Perimeter of the circle: {perimeter:F2}");
        }
        else if (choice == 'X')
        {
            Console.WriteLine("Exiting application...");
        }
        else
        {
            Console.WriteLine("Invalid choice. Please try again.");
        }
    }
}

