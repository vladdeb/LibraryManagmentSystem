using System;

namespace LibraryManagmentSystem.Exceptions;

internal class EItemNotAvailableException : Exception
{
    public EItemNotAvailableException() { }
    public EItemNotAvailableException(string message) : base(message) { }
}