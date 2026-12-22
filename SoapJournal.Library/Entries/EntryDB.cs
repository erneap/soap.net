using System;
using System.Data.Common;
using System.Globalization;

namespace SoapJournal.Library.Entries;

/// <summary>
/// This object defines a user's list of entries within the database.  The list 
/// object contains a year's entries
/// </summary>
public class EntryDB 
{
    public string? Id { get; set; } = "";
    public string? UserId { get; set; } = "";
    public DateTime? EntryDate { get; set; } = new DateTime(0);
    public string? Entry { get; set; } = "";
}
