using System;
using System.Collections.Generic;
using System.Text;

public class Book : LibraryItem
{
    protected string _author;
    public string Author { get { return _author; } }
    protected string _isbn;
    public string ISBN { get { return _isbn; } }
    protected int _pages;
    public int Pages { get { return _pages; } }
    public Book(int id, string title, int year, string author, string publisherName, string publisherCity, string iSBN, int pages)
        : base(id, title, year, publisherName, publisherCity)
    {
        _author = author;
        _isbn = iSBN;
        _pages = pages;
    }
    public override string GetTypeName()
    {
        return "Book";
    }
    public override string GetDescription()
    {
        String res = base.GetDescription();
        res += String.Format("Author: {0}; ISBN: {1}; Pages: {2};",
            _author,
            _isbn,
            _pages);
        return res;
    }
}