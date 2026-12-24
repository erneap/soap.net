using System;
using SoapJournal.Library.Bible;
using SoapJournal.Library.Entries;
using SoapJournal.Library.Users;

namespace SoapJournal.Library.Web;

public class LoginResponse
{
    public string? Token { get; set; }
    public User? User { get; set; }
    public List<Entry> Entries { get; set; } = new List<Entry>();
}


public class InitialResponse
{
    public List<Book> Books { get; set; } = new List<Book>();
    public List<Translation> Translations { get; set; } = new List<Translation>();
    public List<Plan> Plans { get; set; } = new List<Plan>();
}