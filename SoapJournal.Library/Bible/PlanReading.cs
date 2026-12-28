using System;
using MongoDB.Bson.Serialization.Attributes;

namespace SoapJournal.Library.Bible;

public class PlanReading : IComparable<PlanReading>
{
    [BsonElement("id")]
    public int Id { get; set; } = -1;
    [BsonElement("book")]
    public string Book { get; set; } = "";
    [BsonElement("chapter")]
    public int Chapter { get; set; } = 0;
    [BsonElement("verseStart")]
    public int? StartingVerse { get; set; }
    [BsonElement("verseEnd")]
    public int? EndingVerse { get; set; }

    public int CompareTo(PlanReading? other)
    {
        if (other is null) return 1;
        return this.Id.CompareTo(other.Id);
    }

    public void Update(string field, string value)
    {
        switch (field.ToLower())
        {
            case "book":
                this.Book = value;
                break;
            case "chapter":
                this.Chapter = Convert.ToInt32(value);
                break;
            case "start":
            case "startverse":
            case "startingverse":
                this.StartingVerse = Convert.ToInt32(value);
                break;
            case "end":
            case "ending":
            case "endverse":
            case "endingverse":
                this.EndingVerse = Convert.ToInt32(value);
                break;
        }
    }
}
