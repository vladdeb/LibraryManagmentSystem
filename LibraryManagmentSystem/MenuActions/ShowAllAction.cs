using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.MenuActions
{
    internal class ShowAllAction : IMenuAction
    {
        public string Description => "Show All";
        public void Execute(LibraryManager manager) => manager.ShowAll();
    }
}
