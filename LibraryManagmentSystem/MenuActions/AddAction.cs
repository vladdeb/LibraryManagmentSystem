using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.MenuActions
{
    internal class AddAction : IMenuAction
    {
        public string Description => "Add item";
        public void Execute(LibraryManager manager) => manager.AddItem();
    }
}
