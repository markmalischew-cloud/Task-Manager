// TaskItem.cs
class TaskItem
{
    // Свойства и автосвойства
    private string _title = "";
    private Priority _priority = Priority.Normal;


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

    public Priority Priority
    {
        get => _priority;
        set
        {
            if (!Enum.IsDefined(value)) 
            { 
                throw new ArgumentOutOfRangeException(nameof(value), "Некорректное значение приоритета.");
            }
            _priority = value;   
        }
    }
 
    public DateOnly? Deadline { get; set; }

    public DateTime CreatedAt { get; }  

    public bool IsCompleted { get; private set; } // только внутри класса устанавливается значение

    public bool IsOverdue
        => !IsCompleted && Deadline is not null && Deadline < DateOnly.FromDateTime(DateTime.Today);

    // Конструкторы
    public TaskItem(string title, string? description, Priority priority, DateOnly? deadline) 
    {
        Title = title;
        Description = description;
        Priority = priority;
        Deadline = deadline;
        CreatedAt = DateTime.Now; 
    }

    public TaskItem(string title) : this(title, null, Priority.Normal, null)
    {}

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