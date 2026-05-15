using LibraryManagmentSystem.Factories;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.Serializers
{
    internal interface ILibrarySerializer
    {
        void Serialize(in string filePath, in List<LibraryItem> items);
        List<LibraryItem> Deserialize(in string filePath);
    }
}
