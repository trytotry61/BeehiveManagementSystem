using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
public enum ItemStatus
{
    active,
    completed
}
public class Model
{
    private string Description;
    private string DateString;
    public Model(string DateString, string Description, ItemStatus Status = ItemStatus.active)
    {
        Id = Guid.NewGuid();
        this.DateString = DateString;
        this.Status = Status;
        this.Description = Description;
    }


    public ItemStatus Status
    {
        get;
        set;
    }
    public string GetDateString
    {
        get
        {
            return DateString;
        }
        set
        {
            DateTime dateTime;
            if (DateTime.TryParse(value, out dateTime))
            {
                DateString = value;
            }
            else
            {
                throw new Exception("Date is not valid");
            }
        }
    }
    public Guid Id
    {
        get;
        private set;
    }
    public string GetDaescription
    {
        get
        {
            return Description;

        }
        set
        {
            if (!String.IsNullOrEmpty(value))
            {
                Description = value;
            }
            else
            {
                throw new Exception("Description can't null");
            }
        }
    }
    public override string ToString()
    {
        return $"[{Id}] {DateString} - {Description} ({Status})";
    }



}

public class TodoItemDto
{
    public Guid id { get; set; }
    public string DateString { get; set; }
    public string Description { get; set; }
    public ItemStatus Status { get; set; }
}
public  class ImportData
{
    public DateTime ExportDate { get; set; }
    public int TotalItems { get; set; }
    public int ActiveItems { get; set; }
    public int CompletedItems { get; set; }
    public List<TodoItemDto> Items { get; set; }
}
public class Service
{
    private readonly List<Model> items = new();

    public Model NewDate()
    {
        Console.WriteLine("Введите дату события в формате дд/мм/гг");
        string dateString = Console.ReadLine();
        ItemStatus status = ItemStatus.active;
        Console.WriteLine("Введите описание события ");
        string description = Console.ReadLine();
        Model value = new Model(dateString, description, status);
        items.Add(value);
        return value;
    }
    public Model FindById(Guid id)
    {
        return items.FirstOrDefault(item => item.Id == id);
    }

    public bool Remove(Guid id)
    {
        var item = FindById(id);
        if (item != null)
        {
            return items.Remove(item);
        }
        return false;
    }
    public void GetAllTask()
    {
        if (items.Count == 0)
        {
            Console.WriteLine("Task is empty");
        }
        else
        {
            foreach (var item in items)
            {
                Console.WriteLine(item.ToString());
            }
        }
    }
    public bool EditDateString(Guid Id, string NewDateString)
    {
        var item = FindById(Id);
        if (item.Id != null)
        {
            try
            {
                item.GetDateString = NewDateString;
                return true;
            }
            catch
            {
                return false;
            }
        }
        return false;

    }
    public bool EditDescription(Guid id, string NewDescription)
    {
        var item = FindById(id);
        if (item.Id != null)
        {
            try
            {
                item.GetDaescription = NewDescription;
                return true;
            }
            catch
            {
                return false;
            }


        }
        return false;
    }
    public bool EditStatus(Guid id, ItemStatus newStatus)
    {
        var item = FindById(id);
        if (item.Id != null)
        {
            item.Status = newStatus;
            return true;
        }
        return false;
    }
    public void ExportToTxt(string filePath = null)
    {
        if (items.Count == 0)
        {
            Console.WriteLine("Данные для экспорта не найдены");
            return;
        }
        if (string.IsNullOrEmpty(filePath))
        {
            string timestamp = DateTime.Now.ToString("yyyy/MM/dd_HH-mm-ss");
            filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"to_do_export_{timestamp}.txt");
        }
        try
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {

                writer.WriteLine("=====================================");
                writer.WriteLine("         To-Do List Export           ");
                writer.WriteLine("-------------------------------------");
                writer.WriteLine($"Дата экспорта:{DateTime.Now:dd.MM.yyyy HH:mm}");
                writer.WriteLine("=====================================");
                writer.WriteLine();
                writer.WriteLine($"количество задач:{items.Count}");
                writer.WriteLine($"Активных:{items.Count(i => i.Status == ItemStatus.active)}");
                writer.WriteLine($"Завершенных:{items.Count(i => i.Status == ItemStatus.completed)}");
                writer.WriteLine();
                writer.WriteLine("-------------------------------------");
                int index = 1;
                foreach (var item in items)
                {
                    writer.WriteLine($"{index,3} ID:{item.Id}");
                    writer.WriteLine($"Дата:{item.GetDateString}");
                    writer.WriteLine($"Описание:{item.GetDaescription}");
                    writer.WriteLine($"Статус:{item.Status}");
                    writer.WriteLine();
                    writer.WriteLine("----------------------------------");
                    index++;
                }
            }
            Console.WriteLine("Данные успешно сохранены");
            Console.WriteLine($" по пути :{filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{ex.Message}");
        }
    }
    public void ExportToJSON(string filePath = null)
    {
        if (items.Count == 0)
        {
            Console.WriteLine("Данные для экспорта не найдены");
            return;
        }
        if (string.IsNullOrEmpty(filePath))
        {
            string timestamp = DateTime.Now.ToString("yyyy/MM/dd_HH-mm-ss");
            filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"todo_export_{timestamp}.json");
        }
        try
        {
            var ietmDto = items.Select(item => new TodoItemDto
            {
                id = item.Id,
                DateString = item.GetDateString,
                Description = item.GetDaescription,
                Status = item.Status
            }).ToList();
            var exportData = new
            {
                ExportDate = DateTime.Now,
                TotalItems = ietmDto.Count,
                ActiveItems = ietmDto.Count(i => i.Status == ItemStatus.active),
                CompletedItem = ietmDto.Count(i => i.Status == ItemStatus.completed),
                Items=ietmDto
            };
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                Encoder=System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string jsonString = JsonSerializer.Serialize(exportData, options);
            File.WriteAllText(filePath, jsonString, Encoding.UTF8);
            Console.WriteLine($"Данные успешно экспортирвоаны в JSON файл: ");
            Console.WriteLine($"{filePath}");

        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ощибка при экспорте в JSON {ex.Message}");
        }

    }
    public bool ImportFromJSON(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Файл не найден {filePath}");
            return false;
        }
        try
        {
            string jsonString = File.ReadAllText(filePath, Encoding.UTF8);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var importData=JsonSerializer.Deserialize<ImportData>(jsonString,options);
            if (importData?.Items == null || importData.Items.Count == 0)
            {
                Console.WriteLine("Нет данных для импорта");
                return false;
            }
            foreach (var itemDto in importData.Items)
            {
                var item = new Model(itemDto.DateString, itemDto.Description, itemDto.Status);
                items.Add(item);

            }
            Console.WriteLine($"Импортировано {importData.Items.Count} задач в файл");
            Console.WriteLine($"{filePath}");
            return true;

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка в импорте в файл JSON {ex.Message}");
            return false;
        }
    }



}

public class Display
{
    private readonly Service _service;
    public Display(Service service)

    {
        _service = service;
    }
    public void Run()
    {
        while (true)
        {

            Console.WriteLine("          Главное меню           ");
            Console.WriteLine("=================================");
            Console.WriteLine("          Возможности            ");
            Console.WriteLine("1.Создание события               ");
            Console.WriteLine("2.Вывод событий по id            ");
            Console.WriteLine("3.Запись в файл формата .txt     ");
            Console.WriteLine("4.Запись в файл формата JSON     ");
            Console.WriteLine("5.Импорт из JSON файлы           ");
            Console.WriteLine("6.Изменения статуса события      ");
            Console.WriteLine("7.Изменение описания события     ");
            Console.WriteLine("8.Измнение даты события          ");
            Console.WriteLine("9.Вывод всех событий             ");
            Console.WriteLine("10.Завершение работы              ");
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Выберите действие:");
            string choise = Console.ReadLine();
            switch (choise)
            {
                case "1": _service.NewDate(); break;
                case "2": FindItem(); break;
                case "3": _service.ExportToTxt(); break;
                case "4": _service.ExportToJSON(); break;
                case "5":ImportFromJSON();break;
                case "6": ChangeStatus(); break;
                case "7": ChangeDescription(); break;
                case "8": ChangeDateString(); break;
                case "9": _service.GetAllTask(); break;
                case "10": return;
                default: Console.WriteLine("Неверный выбор"); break;

            }
        }
    }
    private void ChangeDescription()
    {
        Console.WriteLine("Введите ID события:");
        if (Guid.TryParse(Console.ReadLine(), out Guid id))
        {
            var item = _service.FindById(id);
            if (item.Id != null)
            {
                string newDesc = Console.ReadLine();
                _service.EditDescription(item.Id, newDesc);
                Console.WriteLine("Описание обновлено!");
            }
            else
            {
                Console.WriteLine("Событие не найдено");
            }

        }
        else
        {
            Console.WriteLine("Неверный формат ID");
        }
    }
    private void ChangeStatus()
    {
        Console.WriteLine("Введите Id события:");
        if (Guid.TryParse(Console.ReadLine(), out Guid id))
        {
            var item = _service.FindById(id);
            if (item.Id != null)
            {
                _service.EditStatus(item.Id, ItemStatus.completed);
                Console.WriteLine("Статус события изменен");
            }

            else
            {
                Console.WriteLine("Событие не найдено!");
            }
        }
        else
        {
            Console.WriteLine("Неверный формат id");
        }
    }
    private void ChangeDateString()
    {
        Console.WriteLine("Введите Id события");
        if (Guid.TryParse(Console.ReadLine(), out Guid id))
        {
            var item = _service.FindById(id);
            if (item.Id != null)
            {
                Console.WriteLine("Изменение даты события в формате дд/мм/гг");
                string NewDateString = Console.ReadLine();
                _service.EditDateString(item.Id, NewDateString);
            }
            else
            {
                Console.WriteLine("Событие не найдено");
            }
        }
        else
        {
            Console.WriteLine("Неверный формат id");
        }
    }
    private void FindItem()
    {
        Console.WriteLine("Введите id события:");
        if (Guid.TryParse(Console.ReadLine(), out Guid id))
        {
            var item = _service.FindById(id);
            if (item.Id != null)
            {
                Console.WriteLine("Начало поиска....");
                Console.WriteLine(_service.FindById(item.Id));

            }
            else
            {
                Console.WriteLine("Событие не найдено");
            }

        }
        else
        {
            Console.WriteLine("Неправильный формат Id");
        }
    }
    private void ImportFromJSON()
    {
        Console.WriteLine("=======Импорт из JSON======");
        Console.WriteLine("---------------------------");
        Console.Write("Введите путь к JSON файлу");
        string filePath=Console.ReadLine();
        if (string.IsNullOrWhiteSpace(filePath))
        {
            Console.WriteLine($"Файл {filePath} не найден");
            return;
        }
        _service.ImportFromJSON(filePath);
    }
}
class ToDoList
{
    public static void Main()
    {
        Service service =new Service();
        Display display =new Display(service);
        display.Run();

    }
}