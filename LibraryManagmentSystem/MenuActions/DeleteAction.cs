using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.MenuActions
{
    internal class DeleteAction : IMenuAction
    {
        public string Description => "Delete action";
        public void Execute(LibraryManager manager) => manager.DeleteItem();
    }
}
