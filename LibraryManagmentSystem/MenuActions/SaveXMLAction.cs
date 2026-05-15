using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.MenuActions
{
    internal class SaveXMLAction : IMenuAction
    {
        public string Description => "Save as xml";
        public void Execute(LibraryManager manager) => manager.SaveXML();
    }
}
