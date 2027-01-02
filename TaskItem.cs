// TaskItem.cs
internal class TaskItem
{
    // Свойства и автосвойства
    private string _title;
    private Priority _priority = Priority.Normal;


    public string Title
    {
        get => _title;
        set => _title = ValidateTitle(value); // Валидация при каждом изменении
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
        _title = ValidateTitle(title); // Валидация при создании
        Description = description;
        Priority = priority;
        Deadline = deadline;
        CreatedAt = DateTime.Now; 
    }

    public TaskItem(string title) : this(title, null, Priority.Normal, null)
    {}

    // Методы задачи
    private string ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Название задачи не должно быть пустым или состоять только из пробелов.", nameof(title));
        }
        return title.Trim();
    }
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