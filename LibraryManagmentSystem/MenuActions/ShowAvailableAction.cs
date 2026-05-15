using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.MenuActions
{
    internal class ShowAvailableAction : IMenuAction
    {
        public string Description => "Show Available";
        public void Execute(LibraryManager manager) => manager.ShowAvailable();
    }
}
