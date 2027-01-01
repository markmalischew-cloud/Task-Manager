// Program.cs
// task1
TaskItem task1 = new TaskItem();
task1.Title = "Готовка";
task1.Deadline = new DateOnly(2026, 01, 01);
Console.WriteLine($"Просрочена ли задача: {task1.IsOverdue}"); // true
task1.MarkAsDone();
Console.WriteLine($"Просрочена ли задача: {task1.IsOverdue}"); // false
string taskInfo = task1.GetSummary();
Console.WriteLine(taskInfo);

// task2

TaskItem task2 = new TaskItem();
try
{
    task2.Title = "";
}
catch (ArgumentException ex) { Console.WriteLine($"Неверные данные: {ex.Message}"); }
