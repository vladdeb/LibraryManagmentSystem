using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using LibraryManagmentSystem.Exceptions;

namespace LibraryManagmentSystem;

public class Library
{
    private List<LibraryItem> _items = new List<LibraryItem>();
    public int Size { get; private set; }
    public void AddItem(LibraryItem item)
    {
        _items.Add(item);
        Size++;
    }
    public void AddItems(List<LibraryItem> items)
    {
        foreach (LibraryItem item in items)
        {
            AddItem(item);
        }
    }
    public bool RemoveById(int id)
    {
        var item = FindItem(id);
        if (item != null)
        {
            item.Dispose();
            _items.Remove(item);
            Size--;
            return true;
        }
        return false;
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
            Console.WriteLine("---------------------------\n" + item.GetTypeName() + "; " + desc);
        }
        if (Size == 0)
        {
            Console.WriteLine("No items");
        }
    }

    public void DisplayAvailableItems()
    {
        int available = 0;
        foreach (LibraryItem item in _items)
        {
            if(item.IsAvailable)
            {    
                string desc = item.GetDescription();
                Console.WriteLine("---------------------------\n" + item.GetTypeName() + "; " + desc);
                available++;
            }
        }
        if (available == 0)
        {
            Console.WriteLine("No available items");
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

    public List<LibraryItem> GetList()
    {
        return _items;
    }
    public void Clear()
    {
        foreach (var item in _items)
        {
            item.Dispose();
        }
        _items.Clear();
        Size = 0;
    } 
}