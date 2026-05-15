using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem;

public class Magazine : LibraryItem
{
    protected int _issueNumber;
    public int IssueNumber {  get { return _issueNumber; } set { _issueNumber = value; } }
    public Magazine(int id, string title, int year, string publisherName, string publisherCity, int issueNumber)
        : base(id, title, year, publisherName, publisherCity) { 
        _issueNumber = issueNumber;
    }
    public Magazine() { }
    public override void Dispose()
    {
        
    }
    ~Magazine()
    {
        Dispose();
    }

    public override string GetDescription()
    {
        String res = base.GetDescription();
        res += String.Format("Issue Number: {0};",
            _issueNumber);
        return res;
    }
    public override string GetTypeName()
    {
        return "Magazine";
    }
}
