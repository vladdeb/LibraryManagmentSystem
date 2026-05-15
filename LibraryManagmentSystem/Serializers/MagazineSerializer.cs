using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.Serializers
{
    internal class MagazineSerializer : IItemSerializer
    {
        public virtual string TypeName => "Magazine";
        public MagazineSerializer() { }
        public virtual string TextSerialize(LibraryItem item)
        {
            Magazine magazine = (Magazine)item;
            return $"{magazine.GetTypeName()}|{magazine.Id}|{magazine.Title}|{magazine.Year}|{magazine.PublisherInfo.Name}|{magazine.PublisherInfo.City}|{magazine.IssueNumber}";
        }
    }
}
