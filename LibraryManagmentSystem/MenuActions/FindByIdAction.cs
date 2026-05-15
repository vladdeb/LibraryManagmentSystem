using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.MenuActions
{
    internal class FindByIdAction : IMenuAction
    {
        public string Description => "Find by id";
        public void Execute(LibraryManager manager) => manager.FindById();
    }
}
