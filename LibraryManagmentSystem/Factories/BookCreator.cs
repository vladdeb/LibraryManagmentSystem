using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace LibraryManagmentSystem.Factories
{
    internal class BookCreator : ILibraryCreator
    {
        public string TypeName => "Book";
        public LibraryItem Create(int id)
        {
            String title, isbn, author, publisherName, publisherCity;
            int year, pages;
            Utils.AskBook(out title, out year, out publisherName, out publisherCity, out author, out isbn, out pages);
            return new Book(id, title, year, author, publisherName, publisherCity, isbn, pages);
        }
        public LibraryItem Create(string[] data)
        {
            string isbn = data[6];
            if (!Utils.CheckISBN(isbn) || Book.IsISBNUsed(isbn))
            {
                throw new FormatException();
            }
            return new Book(
                int.Parse(data[0]),
                data[1],
                int.Parse(data[2]),
                data[3],
                data[4],
                data[5],
                data[6],
                int.Parse(data[7])
            );
        }
    }
}
