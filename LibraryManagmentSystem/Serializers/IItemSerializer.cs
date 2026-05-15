using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.Serializers
{
    internal interface IItemSerializer
    {
        string TypeName { get; }
        public string TextSerialize(LibraryItem item);
    }
}
