using System;
using System.IO;

class Program
{
    static string filePath = "tasks.txt";

    static void ShowTasks()
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine("No tasks yet.");
            return;
        }

        var tasks = File.ReadAllLines(filePath);
        for (int i = 0; i < tasks.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {tasks[i]}");
        }
    }

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== TASK APP ===");
            Console.WriteLine("1. Show Tasks");
            Console.WriteLine("2. Exit");

            Console.Write("Choose: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                ShowTasks();
            }
            else if (choice == "2")
            {
                break;
            }
        }
    }
}