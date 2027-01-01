// TaskItem.cs
class TaskItem
{
    private string _title = "";


    public string Title
    {
        get => _title;

        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Название задачи не должно быть пустым или состоять только из пробелов.", nameof(value));
            }
            _title = value.Trim();
        }
    }
    
    public string? Description { get; set; }

    public Priority Priority { get; set; } = Priority.Low;

    public DateOnly? Deadline { get; set; }

    public bool IsCompleted { get; private set; } // только внутри класса устанавливается значение

    public bool IsOverdue
        => !IsCompleted && Deadline is not null && Deadline < DateOnly.FromDateTime(DateTime.Today);

    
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