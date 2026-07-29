using System;
using System.Collections.Generic;




public enum ItemStatus
{
    active,
    completed
}
public class Model
{
    private string Description;
    private string DateString;
    private Guid nextId;
    public Model(string DateString, string Description, ItemStatus Status = ItemStatus.active)
    {
        nextId = Guid.NewGuid();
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
        return $"[{Id.ToString().Substring(0, 8)}] {DateString} - {Description} ({Status})";
    }


}
public class Service
{
    private readonly List<Model> items = new();

    public Model NewDate()
    {
        string dateString = Console.ReadLine();
        ItemStatus status = ItemStatus.active;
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
            Console.WriteLine("5.Изменения статуса события      ");
            Console.WriteLine("6.Изменение описания события     ");
            Console.WriteLine("7.Измнение даты события          ");
            Console.WriteLine("8.Вывод всех событий             ");
            Console.WriteLine("9.Завершение работы              ");
            Console.WriteLine("---------------------------------");
            Console.WriteLine("выберите действие:");
            string choise = Console.ReadLine();
            switch (choise)
            {
                case "1": _service.NewDate(); break;
                case "2":FindItem();break;
                case "5":ChangeStatus();break;
                case "6":ChangeDescription();break;
                case "7":ChangeDateString();break;
                case "8": _service.GetAllTask(); break;
                case "9": return;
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
        if(Guid.TryParse(Console.ReadLine(),out Guid id))
        {
            var item=_service.FindById(id);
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
}
class ToDoList
{
    public static void Main()
    {

    }
}