using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.Exceptions
{
    internal class FactoryNotFoundException : Exception
    {
        public FactoryNotFoundException() : base() { }
        public FactoryNotFoundException(string message) : base(message) { }
    }
}
