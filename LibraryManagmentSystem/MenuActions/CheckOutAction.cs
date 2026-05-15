using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.MenuActions
{
    internal class CheckOutAction : IMenuAction
    {
        public string Description => "Check out";
        public void Execute(LibraryManager manager) => manager.CheckOutItem();
    }
}
