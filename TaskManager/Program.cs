using System.Threading.Tasks;

/// <summary>
/// Менеджер по управлени задачами.
/// </summary>
public interface ITaskManager
{
    /// <summary>
    /// Создание задачи.
    /// </summary>
    /// <param name="description">Описание задачи.</param>
    /// <param name="status">Статус задачи.</param>
    /// <param name="priority">Приоритет задачи.</param>
    /// <param name="date">Дата создания задачи.</param>
    /// <returns>Результат создания задачи [TRUE|FALSE]</returns>
    public bool AddTask(string description, string status, string priority, DateTimeOffset date);

    /// <summary>
    /// Удалить задачи с определнным статусом.
    /// </summary>
    /// <param name="status">Статус</param>
    /// <returns>Кол-во удаленных задач</returns>
    public int DeleteTaskByStatus(string status);

    /// <summary>
    /// Фильтровать задачи по полям. Было бы неплохо использовать Query.
    /// </summary>
    /// <param name="status"></param>
    /// <param name="priority"></param>
    public void FilterTasks(string status = "Не выполнено", string priority = "");

    /// <summary>
    /// Получить все задачи из хранилища.
    /// </summary>
    public IDictionary<int, Task> GetAllTasks();

    /// <summary>
    /// Изменить статус задачи.
    /// </summary>
    /// <param name="taskId">Уникальный идентификатор задачи.</param>
    /// <param name="status">Новый статус задачи.</param>
    /// <returns>Результат выполнения [TRUE:FALSE]</returns>
    public bool ChangeStatusTask(int taskId, string status);
}

/// <summary>
/// Доменная модель представляющая сущность задачи.
/// </summary>
public class Task
{
    /// <summary>
    /// Конструктор создания новой задачи.
    /// </summary>
    /// <param name="description">Описание.</param>
    /// <param name="status">Статус.</param>
    /// <param name="priority">Приоритет.</param>
    /// <param name="createdDate">Дата создания.</param>
    public Task(string description, string status, string priority, DateTimeOffset createdDate)
    {
        Description = description;
        Status = status;
        Priority = priority;
        CreatedDate = createdDate;
    }

    /// <summary>
    /// Описание задачи
    /// </summary>
    public string Description { get; private set; }

    /// <summary>
    /// Статус задачи
    /// </summary>
    public string Status { get; private set; }

    /// <summary>
    /// Приоритет задачи
    /// </summary>
    public string Priority { get; private set; }

    /// <summary>
    /// Дата создания задачи.
    /// </summary>
    public DateTimeOffset CreatedDate { get; private set; }

    /// <summary>
    /// Дата создания задачи. Конвертирована в строку.
    /// </summary>
    public string CreatedAt
    { get { return CreatedDate.ToString("G"); } }

    public void ChangeStatus(string status) => Status = status;
}

/// <summary>
/// Реализация менеджера по управлени задачами.
/// Суммари по методам описывать в реализующем классе нет необходимости.
/// </summary>
public class TaskManager
{
    private Dictionary<int, Task> _tasks;

    public TaskManager()
    {
        _tasks = [];
    }

    public bool AddTask(string description, string status, string priority, DateTimeOffset date)
    {
        var task = new Task(description, status, priority, date);
        _tasks.Add(_tasks.Count() + 1, task);
        return true;
    }

    public int DeleteTaskByStatus(string status)
    {
        int count = 0;
        var idsToRemove = _tasks
            .Where(kvp => kvp.Value.Status == status)
            .Select(kvp => kvp.Key)
            .ToList();

        foreach (var taskId in idsToRemove)
        {
            _tasks.Remove(taskId);
            count++;
        }
        return count;
    }

    public IDictionary<int, Task> FilterTasks(string status = "Не выполнено", string priority = "")
    {
        var filteredTasks = new Dictionary<int, Task>();
        int newId = 0;

        foreach (var task in _tasks.Values)
        {
            if (task.Status == status && (string.IsNullOrEmpty(priority) || task.Priority == priority))
            {
                newId++;
                filteredTasks[newId] = task;
            }
        }

        return filteredTasks;
    }

    public IDictionary<int, Task> GetAllTasks() => _tasks;

    public bool ChangeStatusTask(int taskId, string status)
    {
        if (_tasks.ContainsKey(taskId))
        {
            _tasks[taskId].ChangeStatus(status);
            return true;
        }
        return false;
    }
}

internal static class ConsoleHelper
{
    public static void ShowTasks(IDictionary<int, Task> showTasks)
    {
        foreach (var kvp in showTasks)
        {
            string statusIcon = kvp.Value.Status == "Выполнено" ? "✅" : "❌";
            Console.WriteLine($"id: {kvp.Key}");
            Console.WriteLine($"Описание: {kvp.Value.Description}");
            Console.WriteLine($"    Статус: {statusIcon}");
            Console.WriteLine($"    Приоритет: {kvp.Value.Priority}");
            Console.WriteLine($"    Дата создания: {kvp.Value.CreatedAt}");
        }
    }

    public static void ShowTasksJson(IDictionary<int, Task> showTasks)
    {
        foreach (var kvp in showTasks)
        {
            Console.WriteLine($"{{ \"id\": {kvp.Key}, \"description\": \"{kvp.Value.Description}\", " +
                            $"\"status\": \"{kvp.Value.Status}\", \"priority\": \"{kvp.Value.Priority}\", " +
                            $"\"created_at\": \"{kvp.Value.CreatedAt}\" }}");
        }
    }
}

// Основная программа
internal class Program
{
    private static void Main()
    {
        var taskManager = new TaskManager();

        // Добавить задачи
        taskManager.AddTask("Купить хлеб", "Не выполнено", "Низкий", new DateTime(2024, 09, 10));
        taskManager.AddTask("Купить молоко", "Выполнено", "Средний", new DateTime(2023, 09, 11));
        taskManager.AddTask("Провести Пары", "Не выполнено", "Высокий", new DateTime(2025, 09, 12));

        // Показать задачи с фильтром
        Console.WriteLine("Фильтр: Не выполнено, Низкий приоритет");
        taskManager.FilterTasks(status: "Не выполнено", priority: "Низкий");
        Console.WriteLine(new string('^', 100) + "\n");

        // Добавить задачи
        taskManager.AddTask("Купить квартиру", "Не выполнено", "Высокий", new DateTime(2025, 11, 26));
        taskManager.AddTask("построить дом", "Выполнено", "Средний", new DateTime(2023, 09, 11));
        taskManager.AddTask("Провести Пары", "Не выполнено", "Высокий", new DateTime(2025, 09, 11));

        // Показать все задачи
        Console.WriteLine("Все задачи:");
        ConsoleHelper.ShowTasks(taskManager.GetAllTasks());
        Console.WriteLine(new string('^', 100) + "\n");

        // Удалить задачи со статусом "Выполнено"
        taskManager.DeleteTaskByStatus("Выполнено");
        Console.WriteLine(new string('^', 100) + "\n");
        Console.WriteLine("Список задач после удаления:");
        ConsoleHelper.ShowTasks(taskManager.GetAllTasks());
        Console.WriteLine(new string('^', 100) + "\n");

        // Изменить статус задачи
        taskManager.ChangeStatusTask(4, "Выполнено");
        Console.WriteLine("Список задач после смены статуса:");
        ConsoleHelper.ShowTasks(taskManager.GetAllTasks());
        Console.WriteLine(new string('^', 100) + "\n");

        // Вывести все задачи в формате JSON-подобном виде
        Console.WriteLine("Все задачи (JSON-подобный формат):");
        var allTasks = taskManager.GetAllTasks();
        ConsoleHelper.ShowTasksJson(allTasks);
    }
}