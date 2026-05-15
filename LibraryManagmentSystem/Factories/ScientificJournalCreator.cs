using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace LibraryManagmentSystem.Factories
{
    internal class ScientificJournalCreator : ILibraryCreator
    {
        public string TypeName => "Scientific Journal";
        public LibraryItem Create(int id)
        {
            String title, publisherName, publisherCity, field;
            int year, issueNumber;
            float impactFactor;
            Utils.AskScientificJournal(out title, out year, out publisherName, out publisherCity, out issueNumber, out field, out impactFactor);
            return new ScientificJournal(id, title, year, publisherName, publisherCity, issueNumber, field, impactFactor);
        }
        public LibraryItem Create(string[] data)
        {
            return new ScientificJournal(
                int.Parse(data[0]),
                data[1],
                int.Parse(data[2]),
                data[3],
                data[4],
                int.Parse(data[5]),
                data[6],
                float.Parse(data[7])
            );
        }
    }
}
