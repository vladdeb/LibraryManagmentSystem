using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.MenuActions
{
    internal interface IMenuAction
    {
        string Description { get; }
        void Execute(LibraryManager manager);
    }
}
