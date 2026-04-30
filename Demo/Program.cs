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

    static void AddTask()
    {
        /* Console.Write("Enter new task: ");
        string task = Console.ReadLine();

        File.AppendAllText(filePath, task + Environment.NewLine);
        Console.WriteLine("Task added!"); */
    }

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== TASK APP ===");
            Console.WriteLine("1. Show Tasks");
            Console.WriteLine("2. Add Task");
            Console.WriteLine("3. Exit");

            Console.Write("Choose: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                ShowTasks();
            }
            else if (choice == "2")
            {
                AddTask();
            }
            else if (choice == "3")
            {
                break;
            }
        }
    }
}