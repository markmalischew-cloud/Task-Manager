// Program.cs
TaskItem task1 = new TaskItem("Готовка", "Приготовить ужин", Priority.High, new DateOnly(2027, 02, 10));
TaskItem task2 = new TaskItem("Программирование");
Console.WriteLine(task1.GetSummary());
Console.WriteLine(task2.GetSummary());
Console.WriteLine(task1.CreatedAt); // Показывает точное время создания

try
{
    TaskItem task3 = new TaskItem("", null, Priority.Normal, null);
}
catch (ArgumentException ex) { Console.WriteLine(ex.Message); }

try
{
    TaskItem task3 = new TaskItem("Сделать дз", null, (Priority)99, null);
}
catch (ArgumentOutOfRangeException ex) { Console.WriteLine(ex.Message); }
