using LibraryManagmentSystem.Exceptions;
using LibraryManagmentSystem.Factories;
using LibraryManagmentSystem.MenuActions;
using LibraryManagmentSystem.Serializers;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.WebRequestMethods;

namespace LibraryManagmentSystem;

internal class LibraryManager
{
    private int _id = 0;
    private Library _library;
    private LibraryFactory _factory = new();
    private Dictionary<int, IMenuAction> _menuActions = new();
    private TextSerializer _serializer;
    private XMLSerializer _XMLSerializer;

    public LibraryManager()
    {
        _library = new Library();
        var creatorTypes = AppDomain.CurrentDomain.GetAssemblies()
        .SelectMany(s => s.GetTypes())
        .Where(p => typeof(ILibraryCreator).IsAssignableFrom(p) && !p.IsInterface && !p.IsAbstract);
        int index = 1;
        foreach (var type in creatorTypes)
        {
            var creator = (ILibraryCreator)Activator.CreateInstance(type);
            _factory.RegisterCreator(index++, creator);
        }
        _serializer = new TextSerializer(_factory);
        _XMLSerializer = new XMLSerializer();
        var menuTypes = AppDomain.CurrentDomain.GetAssemblies()
        .SelectMany(s => s.GetTypes())
        .Where(p => typeof(IMenuAction).IsAssignableFrom(p) && !p.IsInterface && !p.IsAbstract);
        index = 1;
        foreach (var type in menuTypes)
        {
            var action = (IMenuAction)Activator.CreateInstance(type);
            _menuActions[index++] = action;
        }
        //_library.AddItem(new Book(0, "Война и мир", 1869, "Лев Толстой", "АСТ", "Москва", "978-5-17-082650-6", 1225));
        //_library.AddItem(new Book(1, "1984", 1949, "Джордж Оруэлл", "Эксмо", "Москва", "978-5-04-088649-4", 328));
        //_library.AddItem(new Magazine(2, "National Geographic", 2023, "National Geographic Society", "Washington", 5));
        //_library.AddItem(new ScientificJournal(3, "Nature", 2024, "Springer Nature", "Berlin", 7923, "Multidisciplinary", (float)69.5));
        //_library.AddItem(new EBook(4, "Преступление и наказание", 1866, "Фёдор Достоевский", "Эксмо", "Москва", "978-5-04-112000-9", 672, "PDF", 5));
        //_library.AddItem(new AudioBook(5, "Мастер и Маргарита", 1967, "Михаил Булгаков", "АСТ", "Москва", "978-5-17-102403-1", 480, 960 * 60, "Игорь Князев"));
        //_library.AddItem(new Magazine(6, "The Economist", 2024, "The Economist Group", "London", 1));
        //_library.AddItem(new ScientificJournal(7, "The Lancet", 2024, "Elsevier", "Amsterdam", 398, "Medicine", (float)79.3));
        //_library.AddItem(new Book(8, "Улисс", 1922, "Джеймс Джойс", "АСТ", "Москва", "978-5-17-092834-7", 736));
        //_library.AddItem(new EBook(9, "Маленький принц", 1943, "Антуан де Сент-Экзюпери", "Эксмо", "Москва", "978-5-04-118987-7", 96, "EPUB", 2));
        //_id = 10;
    }

    public void Menu()
    {
        foreach(var action in _menuActions)
        {
            Console.WriteLine($"{action.Key}.{action.Value.Description}");
        }
        Console.WriteLine("0.Exit");
    }
    public void AddItem()
    {
        bool done = false;
        do
        {
            foreach (var factoryItem in _factory.GetAvailableTypes())
            {
                Console.WriteLine($"{factoryItem.Key}.Add {factoryItem.Name}");
            }
            int choice;
            Utils.readInt(0, 10000, out choice);
            try
            {
                _library.AddItem(_factory.CreateItem(choice, _id++));
                done = true;
            }
            catch (FactoryNotFoundException e)
            {
                Console.WriteLine("Invalid input");
            }
        } while (!done);
    }

    public void ExecuteAction(int choice)
    {
        if (choice == 0) return;
        if(_menuActions.TryGetValue(choice, out var action))
        {
            action.Execute(this);
        }
        else
        {
            Console.WriteLine("Wrong input");
        }
    }
    

    public void ShowAll()
    {
        _library.DisplayAllItems();
    }

    public void ShowAvailable()
    {
        _library.DisplayAvailableItems();
    }

    public void FindById()
    {
        Console.WriteLine("Enter Id");
        int id;
        Utils.readInt(0, _id, out id);
        try
        {
            Console.WriteLine(_library[id].GetTypeName() + "; " + _library[id].GetDescription());
        }
        catch (EItemNotFoundException)
        {
            Console.Error.WriteLine("No record found");
        }
    }

    public void FindByTitle()
    {
        string title;
        Console.WriteLine("Enter title");
        title = Console.ReadLine();
        List<LibraryItem> foundItems = _library.FindByTitle(title);
        if (foundItems.Count() > 0)
        {
            foreach (LibraryItem item in foundItems)
            {
                String desc = item.GetDescription();
                Console.WriteLine(item.GetTypeName() + "; " + desc);
            }
        }
        else
        {
            Console.WriteLine("Items not found");
        }
    }

    public void CheckOutItem()
    {
        int id;
        Console.WriteLine("Enter Id");
        Utils.readInt(0, _id, out id);
        try
        {
            _library[id].CheckOut();
        }
        catch (EItemNotFoundException)
        {
            Console.Error.WriteLine("No item found");
        }
        catch (EItemNotAvailableException)
        {
            Console.Error.WriteLine("Item not available");
        }
    }

    public void ReturnItem()
    {
        int id;
        Console.WriteLine("Enter Id");
        Utils.readInt(0, _id, out id);
        try
        {
            _library[id].Return();
        }
        catch (EItemNotFoundException)
        {
            Console.Error.WriteLine("No item found");
        }
    }

    public void DeleteItem()
    {
        int id;
        Console.WriteLine("Enter Id");
        Utils.readInt(0, _id, out id);
        _library.RemoveById(id);
    }

    public void SaveTxt()
    {
        Console.Write("Input file name: ");
        string fileName = Console.ReadLine();
        _serializer.Serialize(fileName, _library.GetList());
    }

    public void LoadTxt()
    {
        Console.Write("Input file name: ");
        string fileName = Console.ReadLine();
        List<LibraryItem> text = new List<LibraryItem>();
        try
        {
            text = _serializer.Deserialize(fileName);
        }
        catch(Exception e) 
        {
            Console.WriteLine("Deserialization failed: {0}", e.Message);
        }
        Clear();
        _library.AddItems(text);
        _recalcId();
    }

    public void SaveXML()
    {
        Console.Write("Input file name: ");
        string fileName = Console.ReadLine();
        _XMLSerializer.Serialize(fileName, _library.GetList());
    }

    public void LoadXML()
    {
        Console.Write("Input file name: ");
        string fileName = Console.ReadLine();
        List<LibraryItem> xml = new List<LibraryItem>();
        try
        {
            xml = _XMLSerializer.Deserialize(fileName);
        }
        catch(Exception e) 
        {
            Console.WriteLine("Deserialization failed: {0}", e.Message);
        }
        Clear();
        _library.AddItems(xml);
        _recalcId();
    }
    private void _recalcId()
    {
        foreach (var item in _library.GetList())
        {
            _id = Math.Max(_id, item.Id);
        }
        _id++;
    }

    public void Clear()
    {
        _library.Clear();
        _id = 0;
    }
}