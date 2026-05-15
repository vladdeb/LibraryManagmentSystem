using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace LibraryManagmentSystem.Factories
{
    internal class AudioBookCreator : ILibraryCreator
    {
        public string TypeName => "Audio Book";
        public LibraryItem Create(int id)
        {
            String title, isbn, author, publisherName, publisherCity, narrator;
            int year, pages, duration;
            Utils.AskAudioBook(out title, out year, out publisherName, out publisherCity, out author, out isbn, out pages, out narrator, out duration);
            return new AudioBook(id, title, year, publisherName, publisherCity, author, isbn, pages, duration, narrator);
        }

        public LibraryItem Create(string[] data)
        {
            string isbn = data[6];
            if (!Utils.CheckISBN(isbn))
            {
                throw new FormatException();
            }
            return new AudioBook(
                int.Parse(data[0]),
                data[1],
                int.Parse(data[2]),
                data[3],
                data[4],
                data[5],
                data[6],
                int.Parse(data[7]),
                int.Parse(data[8]),
                data[9]
            );
        }
    }
}
