using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;


public enum ItemStatus
{
    active,
    completed
}
class Model
{
    private string Description;
    private string DateString;
    private Guid nextId;
    public Model(string DateString, string Description, ItemStatus Status = ItemStatus.active)
    {
        nextId=Guid.NewGuid();
        this.DateString = DateString;
        this.Status = Status;
        this.Description = Description;
    }


    public ItemStatus Status
    {
        get { return Status; }
        set { }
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
            if (String.IsNullOrEmpty(value))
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
        return $"[{Id.ToString().Substring(0,8)}] {DateString} - {Description} ({Status})";
    }


}
class Service
{
    private readonly List<Model> items = new();
   
    public Model NewDate()
    {
        string dateString=Console.ReadLine();
        ItemStatus status=ItemStatus.active;
        string description=Console.ReadLine();
        Model value = new Model(dateString, description, status);
        items.Add(value);
        return value;
    }
    public Model FindById(Guid id)
    {
        return items.Find(item=>item.Id==id);
    }

    public bool Remove(Guid id)
    {
        var item=FindById(id);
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
            foreach(var item in items)
            {
                Console.WriteLine(item.ToString());
            }
        }
    }
    public Model EditDateString(Model model, string NewDateString)
    {
        model.GetDateString = NewDateString;
        return model;
    }
    public Model EditDescription(Model model, string NewDescription)
    {
        model.GetDaescription = NewDescription;
        return model;
    }
    public Model EditStatus(Model model, ItemStatus NewStatus)
    {
        if (model.Status == ItemStatus.active)
        {
            model.Status = ItemStatus.completed;
        }
        return model;
    }

}

public class Display
{
    public void Run()

    {
        Service service = new Service();
        Console.WriteLine("          Главное меню           ");
        Console.WriteLine("=================================");
        Console.WriteLine("          Возможности            ");
        Console.WriteLine("1.Создание события               ");
        Console.WriteLine("2.Вывод списка событий по дате   ");
        Console.WriteLine("3.Запись в файл формата .txt     ");
        Console.WriteLine("3.Запись в файл формата JSON     ");
        Console.WriteLine("4.Изменения статуса события      ");
        Console.WriteLine("5.Завершение работы              ");
        Console.WriteLine("выберите действие:");
        string choise = Console.ReadLine();
        switch (choise)
        {
            case "1": service.NewDate(); break;

        }


    }

}
class ToDoList
{
    public static void Main()
    {

    }
}