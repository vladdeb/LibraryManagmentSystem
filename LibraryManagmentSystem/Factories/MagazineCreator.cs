using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace LibraryManagmentSystem.Factories
{
    internal class MagazineCreator : ILibraryCreator
    {
        public string TypeName => "Magazine";
        public LibraryItem Create(int id)
        {
            String title, publisherName, publisherCity;
            int year, issueNumber;
            Utils.AskMagazine(out title, out year, out publisherName, out publisherCity, out issueNumber);
            return new Magazine(id, title, year, publisherName, publisherCity, issueNumber);
        }
        public LibraryItem Create(string[] data)
        {
            return new Magazine(
                int.Parse(data[0]),
                data[1],
                int.Parse(data[2]),
                data[3],
                data[4],
                int.Parse(data[5])
            );
        }
    }
}
