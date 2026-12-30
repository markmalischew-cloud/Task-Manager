// Program.cs
// task1
TaskItem task1 = new TaskItem();
task1.Title = "Готовка";
task1.MarkAsDone();
task1.Deadline = new DateOnly(2026, 10, 21);
string taskInfo = task1.GetSummary();
Console.WriteLine(taskInfo);
// task2
TaskItem task2 = new TaskItem();
task2.Title = "Программирование";
task2.Priority = Priority.High;
task2.Description = "Сделать сегодня 2 раздела по методичке по программированию";
taskInfo = task2.GetSummary();
Console.WriteLine(taskInfo);
// Проверка 
TaskItem copy = task1;
copy.Title = "Не готовка";
Console.WriteLine(copy.Title == task1.Title); // true