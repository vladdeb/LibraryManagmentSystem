using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

namespace LibraryManagmentSystem.Factories
{
    internal class EBookCreator : ILibraryCreator
    {
        public string TypeName => "EBook";
        public LibraryItem Create(int id)
        {
            String title, isbn, author, publisherName, publisherCity, format;
            int year, pages, size;
            Utils.AskEBook(out title, out year, out publisherName, out publisherCity, out author, out isbn, out pages, out format, out size);
            return new EBook(id, title, year, publisherName, publisherCity, author, isbn, pages, format, size);
        }
        public LibraryItem Create(string[] data)
        {
            string isbn = data[6];
            if (!Utils.CheckISBN(isbn))
            {
                throw new FormatException();
            }
            return new EBook(
                int.Parse(data[0]),
                data[1],
                int.Parse(data[2]),
                data[3],
                data[4],
                data[5],
                data[6],
                int.Parse(data[7]),
                data[8],
                int.Parse(data[9])
            );
        }
    }
}
