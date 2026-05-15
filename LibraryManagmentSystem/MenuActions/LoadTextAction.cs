using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.MenuActions
{
    internal class LoadTextAction : IMenuAction
    {
        public string Description => "Load from txt";
        public void Execute(LibraryManager manager) => manager.LoadTxt();
    }
}
