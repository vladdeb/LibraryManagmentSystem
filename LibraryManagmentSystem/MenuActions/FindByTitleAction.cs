using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.MenuActions
{
    internal class FindByTitleAction : IMenuAction
    {
        public string Description => "Find by title";
        public void Execute(LibraryManager manager) => manager.FindByTitle();
    }
}
