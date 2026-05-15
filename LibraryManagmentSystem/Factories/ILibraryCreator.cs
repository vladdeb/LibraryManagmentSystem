using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.Factories
{
    internal interface ILibraryCreator
    {
        string TypeName { get; }
        LibraryItem Create(int id);
        LibraryItem Create(string[] data);
    }
}