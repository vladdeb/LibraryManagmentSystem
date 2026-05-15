using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.MenuActions
{
    internal class ReturnAction : IMenuAction
    {
        public string Description => "Return item";
        public void Execute(LibraryManager manager) => manager.ReturnItem();
    }
}
