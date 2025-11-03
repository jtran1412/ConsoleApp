using System;
using System.Collections.Generic;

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

public class ToDoListFunction
{
    public static void ToDoList()
    {
        var tasks = new List<string>();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Your To-Do List:");
            for (int i = 0; i < tasks.Count; i++)
                Console.WriteLine($"{i + 1}. {tasks[i]}");

            Console.Write("Enter a new task (or leave empty to stop): ");
            string task = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(task)) break;

            tasks.Add(task);
        }
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Enter a number to choose a function:");
        Console.WriteLine("1 - Add two numbers");
        Console.WriteLine("2 - Display numbers up to N");
        Console.WriteLine("3 - Greet user");
        Console.WriteLine("4 - To-Do List");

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
            case "4":
                ToDoListFunction.ToDoList();
                break;
            default:
                Console.WriteLine("Invalid choice");
                break;
        }
    }
}
