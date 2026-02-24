using System;
using System.Collections.Generic;
using System.Text;

public class Library
{
    private List<LibraryItem> _items = new List<LibraryItem>();
    public void AddItem(LibraryItem item)
    {
        _items.Add(item);
    }
    public bool RemoveById(int id)
    {
        return _items.RemoveAll(x => x.Id == id) > 0;
    }

    public LibraryItem? FindItem(int id)
    {
        return _items.Find(x => x.Id == id);
    }

    public List<LibraryItem> FindByTitle(string title)
    {
        return _items.FindAll(x => x.Title == title);
    }

    public void DisplayAllItems()
    {
        foreach (LibraryItem item in _items)
        {
            String desc = item.GetDescription();
            Console.WriteLine(item.GetTypeName() + "; " + desc);
        }
    }

    public void DisplayAvailableItems()
    {
        foreach (LibraryItem item in _items)
        {
            if(item.IsAvailable)
            {    
                String desc = item.GetDescription();
                Console.WriteLine(item.GetTypeName() + "; " + desc);
            }
        }
    }

    public LibraryItem this[int id]
    {
        get
        {
            var item = FindItem(id);
            if (item == null)
                throw new EItemNotFoundException();
            return item;
        }
    }
}