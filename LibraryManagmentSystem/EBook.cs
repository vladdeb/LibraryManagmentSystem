using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem;

public class EBook : Book
{
    protected string _format;
    public string Format { get { return _format; } set { _format = value; } }
    protected int _size;
    public int Size { get { return _size; } set { _size = value; } }
    public EBook(int id, string title, int year, string publisherName, string publisherCity, string author, string iSBN, int pages, string format, int size) :
        base(id, title, year, publisherName, publisherCity, author, iSBN, pages) 
    { 
        _format = format;
        Size = size;
    }
    public EBook() { }

    ~EBook()
    {
        base.Dispose();
    }

    public override string GetDescription()
    {
        String res = base.GetDescription();
        res += String.Format("Format: {0}; Size: {1};",
            _format,
            _size);
        return res;
    }

    public override string GetTypeName()
    {
        return "EBook";
    }
}