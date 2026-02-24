using System;
using System.Collections.Generic;
using System.Text;

public class AudioBook : Book
{
    protected int _duration;
    public int Duration { get { return _duration; } }
    protected string _narrator;
    public string Narrator { get { return _narrator; } }

    public AudioBook(int id, string title, int year, string publisherName, string publisherCity, string author, string iSBN, int pages, int duration, string narrator) :
        base(id, title, year, publisherName, publisherCity, author, iSBN, pages)
    {
        _duration = duration;
        _narrator = narrator;
    }

    public override string GetDescription()
    {
        String durationF = String.Format("{0}:{1}:{2}", _duration / 3600, _duration % 3600 / 60, _duration % 60);
        String res = base.GetDescription();
        res += String.Format("Narrator: {0}; Duration: {1};",
            _narrator,
            durationF);
        return res;
    }

    public override string GetTypeName()
    {
        return "Audio Book";
    }
}
