using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.MenuActions
{
    internal class LoadJSONAction : IMenuAction
    {
        public string Description => "Load from xml";
        public void Execute(LibraryManager manager) => manager.LoadXML();
    }
}
