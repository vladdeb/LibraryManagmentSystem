using LibraryManagmentSystem.Exceptions;
using System;
using System.Text;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace LibraryManagmentSystem;

[XmlInclude(typeof(Book))]
[XmlInclude(typeof(EBook))]
[XmlInclude(typeof(AudioBook))]
[XmlInclude(typeof(Magazine))]
[XmlInclude(typeof(ScientificJournal))]
public abstract class LibraryItem : IDisposable
{
    protected int _id;
    public int Id { get { return _id; } init { _id = value; } }

    protected string _title;
    public string Title { get { return _title; } set { _title = value; } }
    protected int _year;
    public int Year { get { return _year; } set { _year = value; } }
    protected bool _isAvailable;
    public bool IsAvailable { get { return _isAvailable; } init { _isAvailable = value; } }
    public Publisher PublisherInfo;
    public LibraryItem(int id, string title, int year, string publisherName, string publisherCity)
    {
        _id = id;
        _title = title;
        _year = year;
        _isAvailable = true;
        PublisherInfo = new Publisher(publisherName, publisherCity);
    }

    public LibraryItem()
    {

    }

    public abstract void Dispose();

    protected void FinalMessage()
    {
        Console.WriteLine("{1} with id {0} was destroyed", _id, GetTypeName());
    }

    ~LibraryItem() {
        FinalMessage();
    }

    public virtual string GetDescription() {
        String res = String.Format("id: {0}; Title: {1}; Creation year: {2}; {3}; Publisher: {4}({5}); ",
            _id,
            _title,
            _year,
            _isAvailable ? "Available now" : "Not Available",
            PublisherInfo.Name,
            PublisherInfo.City);
        return res;
    }
    public virtual void CheckOut()
    {
        if (_isAvailable)
        {
            _isAvailable = false;
            return;
        }
        else
        {
            throw new EItemNotAvailableException();
        }
    }
    public virtual void Return()
    {
        _isAvailable = true;
    }

    public abstract string GetTypeName();
}

public struct Publisher
{
    public string Name;
    public string City;
    public Publisher(string name, string city)
    {
        Name = name;
        City = city;
    }
}