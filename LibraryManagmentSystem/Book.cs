using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem;

public class Book : LibraryItem
{
    protected static HashSet<string> _isbns = new HashSet<string>();
    public static bool IsISBNUsed(string isbn)
    {
        return _isbns.Contains(isbn);
    }
    protected string _author;
    public string Author { get { return _author; } init { _author = value; } }
    protected string _isbn;
    public string ISBN { get { return _isbn; } init { _isbn = value; } }
    protected int _pages;
    public int Pages { get { return _pages; } init { _pages = value; } }
    public Book(int id, string title, int year, string author, string publisherName, string publisherCity, string iSBN, int pages)
        : base(id, title, year, publisherName, publisherCity)
    {
        _author = author;
        _isbn = iSBN;
        _isbns.Add(ISBN);
        _pages = pages;
    }

    public Book()
    {

    }
    public override void Dispose()
    {

        _isbns.Remove(ISBN);
    }
    ~Book()
    {
        Dispose();
    }

    public override string GetTypeName()
    {
        return "Book";
    }
    public override string GetDescription()
    {
        String res = base.GetDescription();
        res += String.Format("Author: {0}; ISBN: {1}; Pages: {2}; ",
            _author,
            _isbn,
            _pages);
        return res;
    }
}