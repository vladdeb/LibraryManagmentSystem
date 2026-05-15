using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.MenuActions
{
    internal class ClearAction : IMenuAction
    {
        public string Description => "Clear";
        public void Execute(LibraryManager manager) => manager.Clear();
    }
}
