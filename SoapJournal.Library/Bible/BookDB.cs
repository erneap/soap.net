using System;
using MongoDB.Bson.Serialization.Attributes;

namespace SoapJournal.Library.Bible;

public class BookDB 
{
    public int Id { get; set; } = 0;
    public string Abbrev { get; set; } = "";
    public string Title { get; set; } = "";
    public int Chapters { get; set; } = 0;
    public string Testament { get; set; } = "new";
    public bool Apocryphal { get; set; } = false;
}
