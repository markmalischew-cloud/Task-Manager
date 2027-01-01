// TaskItem.cs
class TaskItem
{
    // Поля задачи
    public string Title = "";
    public string? Description;
    public Priority Priority = Priority.Low;
    public DateOnly? Deadline;
    public bool IsCompleted;
    // Методы задачи
    public void MarkAsDone()
    {
        IsCompleted = true;
    }
    public string GetSummary() 
    {
        string statusTask = IsCompleted ? "[X]" : "[ ]";
        return $"{statusTask} | Название: {Title} | Описание: {Description ?? "(Не указано)"} | Приоритет: {Priority} | Срок выполнения: {Deadline?.ToString() ?? "(Не указан)"}";
    }
}