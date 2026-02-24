using System;
using System.Collections.Generic;
using System.Text;

public class ScientificJournal : Magazine
{
    protected string _field;
    public string Field { get { return _field; } }
    protected float _impactFactor;
    public float ImpactFactor { get { return _impactFactor; } set { _impactFactor = value; } }
    public ScientificJournal(int id, string title, int year, string publisherName, string publisherCity, int issueNumber, string field, float impactFactor) 
        : base(id, title, year, publisherName, publisherCity, issueNumber)
    {
        _impactFactor = impactFactor;
        _field = field;
    }

    public override string GetDescription()
    {
        String res = base.GetDescription();
        res += String.Format("Field: {0}; Impact factor: {1};",
            _field,
            _impactFactor);
        return res;
    }

    public override string GetTypeName()
    {
        return "Scientific Journal";
    }
}
