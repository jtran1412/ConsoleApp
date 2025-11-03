using System;

public class AddFunction
{
    public static void Add()
    {
        Console.Write("Enter the first number: ");
        int number1 = int.Parse(Console.ReadLine());
        Console.Write("Enter the second number: ");
        int number2 = int.Parse(Console.ReadLine());
        Console.WriteLine(number1 + number2);
    }
}

public class DisplayNumbersFunction
{
    public static void DisplayNumbers()
    {
        Console.Write("Enter a number: ");
        int number = int.Parse(Console.ReadLine());
        for (int i = 1; i <= number; i++)
        {
            Console.WriteLine(i);
        }
    }
}

public class GreetUserFunction
{
    public static void GreetUser()
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();
        Console.WriteLine("Hello " + name + "!");
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Choose a function to run:");
        Console.WriteLine("1 - Add two numbers");
        Console.WriteLine("2 - Display numbers up to N");
        Console.WriteLine("3 - Greet user");
        Console.Write("Enter choice (1/2/3): ");
        
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                AddFunction.Add();
                break;
            case "2":
                DisplayNumbersFunction.DisplayNumbers();
                break;
            case "3":
                GreetUserFunction.GreetUser();
                break;
            default:
                Console.WriteLine("Invalid choice");
                break;
        }
    }
}
