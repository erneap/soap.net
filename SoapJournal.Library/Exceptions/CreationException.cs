using System;

namespace SoapJournal.Library.Exceptions;

public class CreationException : Exception
{
    public CreationException() {}
    public CreationException(string message):base(message) {}
    public CreationException(string message, Exception inner)
        : base(message, inner) {}
}
