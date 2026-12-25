using System;

namespace SoapJournal.Library.Exceptions;

public class TokenException : Exception
{
    public TokenException() {}
    public TokenException(string message) : base(message) {}
    public TokenException(string message, Exception inner) 
        : base(message, inner) {}
}
