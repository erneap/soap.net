using System;

namespace SoapJournal.Library.Web;

public class NewEntryRequest
{
    public string UserID { get; set; } = "";
    public DateTime EntryDate { get; set; } = new DateTime(0);
}
