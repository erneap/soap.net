using System;

namespace SoapJournal.Library.Exceptions;

/// <summary>
/// This class defines an exception class that is used to notify the client
/// or user that the actions was timed and the time limit had expired.
/// </summary>
public class ExpiredException : Exception
{
    public ExpiredException() { }
    public ExpiredException(string message) : base(message) { }
    public ExpiredException(string message, Exception inner) 
        : base(message, inner) { }
}
