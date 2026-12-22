using System;

namespace SoapJournal.Library.Exceptions;

/// <summary>
/// This class defines an exception that is thrown when the matchable criteria 
/// didn't match with what was expected.  Example:  On login, if the user 
/// identifier or the password didn't match, this exception would be thrown.
/// </summary>
public class MismatchException : Exception
{
    public MismatchException() {}
    public MismatchException(string message) : base(message) { }
    public MismatchException(string message, Exception inner)
        : base(message, inner) { }
}
