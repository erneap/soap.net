using System;
using MongoDB.Bson.Serialization.Attributes;

namespace SoapJournal.Library.Bible;

[BsonIgnoreExtraElements]
public class Translation : IComparable<Translation>
{
    [BsonElement("id")]
    public int Id { get; set; } = -1;
    [BsonElement("short")]
    public string Abbreviation { get; set; } = "";
    [BsonElement("long")]
    public string Title { get; set; } = "";

    public int CompareTo(Translation? other)
    {
        if (other is null) return 1;
        return this.Id.CompareTo(other.Id);
    }

    public void Update(string field, string value)
    {
        switch (field.ToLower())
        {
            case "abbrev":
            case "abbreviation":
                this.Abbreviation = value;
                break;
            case "title":
                this.Title = value;
                break;
        }
    }
}
