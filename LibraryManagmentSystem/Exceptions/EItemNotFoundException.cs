using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagmentSystem.Exceptions;

internal class EItemNotFoundException : Exception
{
    public EItemNotFoundException() : base() { }
    public EItemNotFoundException(string message) : base(message) { }
}
