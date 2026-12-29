// Прототип карточки задачи для моего TaskManager
using System.Globalization;
using System.IO;

string error;
string title = "";
while (true)
{
    string? rawTitle = InputTitle();
    if (TryParseTitle(rawTitle, out title, out error)) break;
    if (error == "EOF") return;
    Console.WriteLine(error);
}

string description = InputDescription();

Priority priority = default;
while (true)
{
    string? rawNum = InputPriority();
    if (TryParsePriority(rawNum, out priority, out error)) break;
    if (error == "EOF") return;
    Console.WriteLine(error);
}
Console.WriteLine($"Приоритет задачи выставлен: {priority}");

DateOnly dueDate = default;
DateOnly today = DateOnly.FromDateTime(DateTime.Today);
while (true)
{
    string? rawDate = InputDate();
    if (TryParseDate(rawDate, today, out dueDate, out error)) break;
    if (error == "EOF") return;
    Console.WriteLine(error);
}
Console.WriteLine($"Срок задачи сохранён: {dueDate:dd.MM.yyyy}");

PriorityText(out string priorityText, priority);
DeadLineInfo(out string deadlineInfo, dueDate, today);
StatusTask(out string statusText);

OutputInfoTask(title, description, priorityText, dueDate, statusText, deadlineInfo);

string path = "tasks.txt"; // куда сохраняем
IEnumerable<string> lines =
[
    $"Название: {title} | Описание: {description} | Приоритет: {priority} | Срок: {dueDate:dd.MM.yyyy} | Статус выполнения: {statusText} | {deadlineInfo}" // что сохраняем
];

if (!TrySaveTasks(path, lines, out error))
{
    Console.WriteLine(error);
    return;
}

Console.WriteLine("Задача сохранена.");


static bool TrySaveTasks(string path, IEnumerable<string> lines, out string error)
{
    error = "";
    try
    {
        File.WriteAllLines(path, lines);
        return true;
    }
    catch(UnauthorizedAccessException)
    {
        error = "Нет прав доступа к файлу или папке (возможно, файл открыт или только для чтения).";
        return false;
    }
    catch(DirectoryNotFoundException)
    {
        error = "Указанная папка или директория не существует.";
        return false;
    }
    catch(Exception ex)
    {
        error = $"Ошибка ввода-вывода при сохранении: {ex.Message}";
        return false;
    }
}



static string? InputTitle()
{
    Console.Write("Введите название задачи: ");
    return Console.ReadLine();
}

static bool TryParseTitle(string? rawTitle, out string title, out string error)
{
    title = "";
    error = "";

    if (rawTitle is null)
    {
        error = "EOF";
        return false;
    }

    if (string.IsNullOrWhiteSpace(rawTitle))
    {
        error = "Ошибка: название задачи не должно быть пустым";
        return false;
    }

    string trimmed = rawTitle.Trim();
    bool hasValidChar = false;
    foreach (char ch in trimmed)
    {
        if (char.IsLetterOrDigit(ch))
        {
            hasValidChar = true;
            break;
        }
    }

    if (!hasValidChar)
    {
        error = "Ошибка: в названии задачи должна быть хотя бы одна буква или цифра.";
        return false;
    }

    title = trimmed;
    return true;
}

static string InputDescription()
{
    Console.Write("Введите описание задачи: ");
    string? description = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(description))
    {
        return "(Описание отсутствует)";
    }

    return description.Trim();
}

static string? InputPriority()
{
    Console.Write("Задайте приоритет выполнения вашей задачи (1 - низкий, 2 - нормальный, 3 - высокий): ");
    return Console.ReadLine();
}

static bool TryParsePriority(string? rawNum, out Priority priority, out string error)
{
    priority = default;
    error = "";

    if (rawNum is null)
    {
        error = "EOF";
        return false;
    }

    if (!int.TryParse(rawNum.Trim(), out int num))
    {
        error = "Ошибка: введите число.";
        return false;
    }

    if (!Enum.IsDefined(typeof(Priority), num))
    {
        error = "Ошибка: приоритет должен быть задан цифрой от 1 до 3.";
        return false;
    }

    priority = (Priority)num;
    return true;
}

static string? InputDate()
{
    Console.Write("Введите срок задачи (dd.MM.yyyy): ");
    return Console.ReadLine();
}

static bool TryParseDate(string? rawDate, DateOnly today, out DateOnly dueDate, out string error)
{
    dueDate = default;
    const string dateFormat = "dd.MM.yyyy";
    error = "";

    if (rawDate is null)
    {
        error = "EOF";
        return false;
    }

    string trimmed = rawDate.Trim();

    if (!DateOnly.TryParseExact(
            trimmed,
            dateFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out dueDate))
    {
        error = $"Ошибка: введите дату в формате {dateFormat}.";
        return false;
    }

    if (dueDate < today)
    {
        error = "Ошибка: срок задачи не может быть раньше сегодняшней даты.";
        return false;
    }

    return true;
}

static void PriorityText(out string text, Priority priority)
{
    text = priority switch
    {
        Priority.Low => "Низкий",
        Priority.Normal => "Средний",
        Priority.High => "Высокий",
        _ => "Не определён"
    };
}

static void DeadLineInfo(out string deadlineInfo, DateOnly dueDate, DateOnly today)
{
    int daysLeft = dueDate.DayNumber - today.DayNumber;

    deadlineInfo = daysLeft switch
    {
        < 0 => $"Просрочено на {-daysLeft} дн.",
        0 => "Срок сегодня.",
        _ => $"Осталось дней: {daysLeft}."
    };
}

static void StatusTask(out string statusText)
{
    bool isCompleted = false;
    statusText = isCompleted ? "Выполнено" : "В работе";
}

static void OutputInfoTask(
    string title,
    string description,
    string text,
    DateOnly dueDate,
    string statusText,
    string deadlineInfo)
{
    Console.WriteLine(
        $"Название: {title}\n" +
        $"Описание: {description}\n" +
        $"Приоритет выполнения: {text}\n" +
        $"Срок задачи: {dueDate:dd.MM.yyyy}\n" +
        $"Статус выполнения: {statusText}\n" +
        $"{deadlineInfo}");
}


enum Priority
{
    Low = 1,
    Normal = 2,
    High = 3
}