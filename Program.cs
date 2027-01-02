// Program.cs
TaskItem task1 = new TaskItem("Готовка", "Приготовить ужин", Priority.High, new DateOnly(2027, 02, 10));
TaskItem task2 = new TaskItem("Программирование");
Console.WriteLine(task1.GetSummary());
Console.WriteLine(task2.GetSummary());
Console.WriteLine(task1.CreatedAt); // Показывает точное время создания
task1.Title = "Не готовка"; // Валидно
Console.WriteLine(task1.GetSummary());

try 
{
    task2.Title = ""; // Не валидно: будет исключение
}
catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
