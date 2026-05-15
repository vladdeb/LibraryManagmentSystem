using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.Serializers
{
    internal class BookSerializer : IItemSerializer
    {
        public virtual string TypeName => "Book";
        public BookSerializer() { }
        public virtual string TextSerialize(LibraryItem item)
        {
            Book book = (Book)item;
            return $"{book.GetTypeName()}|{book.Id}|{book.Title}|{book.Year}|{book.Author}|{book.PublisherInfo.Name}|{book.PublisherInfo.City}|{book.ISBN}|{book.Pages}";
        }
    }
}
