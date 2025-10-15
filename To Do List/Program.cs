namespace To_Do_List
{
    class TaskItem
    {
        public string Description { get; set; }
        public bool IsCompleted { get; set; }

        public TaskItem(string description)
        {
            Description = description;
            IsCompleted = false;
        }
    }
    internal class Program
    {
        static bool IsValidInput(int num, List<TaskItem> tasks)
        {
            if (num > 0 && num <= tasks.Count)
            {
                return true;
            }
            return false;
        }
        static void TypeText(string text, int delay = 40)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
            Console.WriteLine();
        }
        static void OutputTasks(List<TaskItem> tasks)
        {
            Console.WriteLine();
            for (int i = 0; i < tasks.Count; i++)
            {
                Console.Write($"{i + 1}. {tasks[i].Description} - ");
                Console.WriteLine(tasks[i].IsCompleted ? "Completed" : "In progress");
            }
            Console.WriteLine();
        }
        static void ChangeTextColor(string text, bool isError = false)
        {
            if (isError)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            else
                Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine(text);
            Console.ResetColor();
        }
        static void Main(string[] args)
        {
            try
            {
                List<TaskItem> tasks = new List<TaskItem>();
                tasks.Add(new TaskItem("Buy groceries"));

                Console.Title = "To-Do List";

                Console.ForegroundColor = ConsoleColor.Blue;
                TypeText("Welcome to your To-Do List App!");
                Console.ResetColor();
                Console.WriteLine();

                bool looping = true;

                Console.WriteLine(@"Please choose an option:
1. View all tasks
2. Add a new task
3. Edit a task
4. Mark a task as completed
5. Delete a task
6. Save and exit");

                while (looping)
                {
                    Console.WriteLine(".................................");
                    Console.Write("Enter your choice (1-6): ");
                    bool success = int.TryParse(Console.ReadLine(), out int taskNum);

                    if (success && taskNum > 0)
                    {
                        if (taskNum == 1)
                        {
                            if (tasks.Count != 0)
                                OutputTasks(tasks);
                            else
                                Console.WriteLine("Your list is empty.");
                        }
                        else if (taskNum == 2)
                        {
                            Console.Write("Enter a new task description: ");
                            string? newTask = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(newTask))
                            {
                                tasks.Add(new TaskItem(newTask));
                                ChangeTextColor("Task added successfully!");
                            }
                            else
                                ChangeTextColor("Task cannot be empty.", true);
                        }
                        else if (taskNum == 3)
                        {
                            OutputTasks(tasks);
                            Console.Write("Enter the task number you want to edit: ");
                            if (int.TryParse(Console.ReadLine(), out int changeDescription) && IsValidInput(changeDescription, tasks))
                            {
                                Console.Write("Please enter a task: ");
                                string? taskDescription = Console.ReadLine();
                                if (!string.IsNullOrWhiteSpace(taskDescription))
                                {
                                    tasks[changeDescription - 1].Description = taskDescription;
                                    ChangeTextColor("Task changed successfully!");
                                }
                                else
                                    ChangeTextColor("Task cannot be empty.", true);
                            }
                            else
                                ChangeTextColor("Invalid choice. Please, try again!", true);
                        }
                        else if (taskNum == 4)
                        {
                            OutputTasks(tasks);
                            Console.Write("Enter the task number you want to mark as completed: ");
                            if (int.TryParse(Console.ReadLine(), out int changeIsCompleted) && IsValidInput(changeIsCompleted, tasks))
                            {
                                tasks[changeIsCompleted - 1].IsCompleted = true;
                                ChangeTextColor("Task changed successfully!");
                            }
                            else
                                ChangeTextColor("Invalid choice. Please, try again!", true);
                        }
                        else if (taskNum == 5)
                        {
                            OutputTasks(tasks);
                            Console.Write("Enter the task number you want to delete: ");
                            if (int.TryParse(Console.ReadLine(), out int deleteTask) && IsValidInput(deleteTask, tasks))
                            {
                                tasks.Remove(tasks[deleteTask - 1]);
                                ChangeTextColor("Task deleted successfully!");
                            }
                            else
                                ChangeTextColor("Invalid choice. Please, try again!", true);
                        }
                        else if (taskNum == 6)
                        {
                            Console.WriteLine();
                            TypeText("Saving your tasks...\r\nAll tasks saved. Goodbye!");

                            looping = false;
                        }
                        else
                            ChangeTextColor("Invalid choice. Please enter a number between 1 and 6.", true);
                    }
                    else
                        ChangeTextColor("Invalid choice. Please enter a number between 1 and 6.", true);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            Console.ReadLine();
        }
    }
}
