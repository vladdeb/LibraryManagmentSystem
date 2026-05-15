using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.MenuActions
{
    internal class SaveTextAction : IMenuAction
    {
        public string Description => "Save as text";
        public void Execute(LibraryManager manager) => manager.SaveTxt();
    }
}
