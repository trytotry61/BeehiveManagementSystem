// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
using System;
using System.Collections.Generic;


public enum ItemStatus
{
    active,
    completed
}
class Model
{
    private string Description;
    private string DateString;
    public Model(string DateString, string Description, ItemStatus Status = ItemStatus.active)
    {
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
    public bool Remove(Model model)
    {
        return items.Remove(model);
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