using System;

public class ToDoList
{
    
    public static string[] tasks = new string[10];

    public static int taskCounter = 0;
    

    public static string AddTask(int tasks)
    {
        
        Console.WriteLine("Add a new task:");
        string newTask = Console.ReadLine();

        //Add the new task to the array if there is space
        if (taskCounter < ToDoList.tasks.Length)
        {
            ToDoList.tasks[taskCounter] = newTask;
            taskCounter++;
            return "Task added successfully.";
        }
        else
        {
            return "Task list is full. Cannot add more tasks.";
        }

    }

    public static void viewTasks()
    {
        Console.WriteLine("Available Tasks {0} : \n", taskCounter);
        
        for (int i= 0; i < tasks.Length && tasks[i] != null; i++)
        {
            Console.WriteLine("Task {0}: {1}",i,tasks[i]);
        }
    }

    public static string CompleteTask(int taskNumber)
    {
        if (taskNumber < 0 || taskNumber >= taskCounter)
        {
            return "Invalid task number.";
        }

        else
        {
            tasks[taskNumber] = tasks[taskNumber] + " - Completed";
            return "Task marked as completed.";
        }       
    
    }

    public static void Main (string[] args)
    {
        
        bool running = true;
        Console.WriteLine("Enter Your Name : ");
        string name = Console.ReadLine();

        while (running)
        {
            
            Console.WriteLine("\n{0}'s To Do List:", name);
            Console.WriteLine("\nSelect an option: 1 , 2, 3, 4");
            Console.WriteLine("1. Add Task");
            Console.WriteLine("2. View Tasks");
            Console.WriteLine("3. Complete Task");
            Console.WriteLine("4. Exit");
            string input = Console.ReadLine();

            switch (input)
            {
                case "1" : 
                    AddTask(taskCounter);
                    break;
                case "2" : 
                    viewTasks();
                    break;
                case "3" : 
                    Console.WriteLine("Enter the task number to complete:");
                    int taskNumber = int.Parse(Console.ReadLine());
                    CompleteTask(taskNumber);
                    break;
                case "4" : 
                    running = false;
                    break;
            }


        }

    }





}




