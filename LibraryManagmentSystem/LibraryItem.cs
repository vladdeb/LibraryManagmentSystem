using System;
using System.Text;

public abstract class LibraryItem
{
    

    protected int _id;
    public int Id { get { return _id; } }
    protected string _title;
    public string Title { get { return _title; } set { _title = value; } }
    protected int _year;
    public int Year { get { return _year; } set { _year = value; } }
    protected bool _isAvailable;
    public bool IsAvailable { get { return _isAvailable; } }
    public Publisher PublisherInfo;
    public LibraryItem(int id, string title, int year, string publisherName, string publisherCity)
    {
        _id = id;
        _title = title;
        _year = year;
        _isAvailable = true;
        PublisherInfo = new Publisher(publisherName, publisherCity);
    }

    ~LibraryItem() { }

    public virtual string GetDescription() {
        String res = String.Format("id: {0}; Title: {1}; Creation year: {2}; {3}; Publisher: {4}({5})",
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
            throw new EItemNotAvailable();
        }
    }
    public virtual void Return()
    {
        _isAvailable = true;
    }

    public abstract string GetTypeName();
}

public class Publisher
{
    protected string _name;
    protected string _city;
    public string Name { get { return _name; } }
    public string City { get { return _city; } }
    public Publisher(string name, string city)
    {
        _name = name;
        _city = city;
    }
}