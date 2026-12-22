using System;
using MongoDB.Bson.Serialization.Attributes;

namespace SoapJournal.Library.Bible;

[BsonIgnoreExtraElements]
public class Book : IComparable<Book>
{
    [BsonElement("id")]
    public int Id { get; set; } = 0;
    [BsonElement("abbrev")]
    public string Abbrev { get; set; } = "";
    [BsonElement("title")]
    public string Title { get; set; } = "";
    [BsonElement("chapters")]
    public int Chapters { get; set; } = 0;
    [BsonElement("testament")]
    public string Testament { get; set; } = "new";
    [BsonElement("apocryphal")]
    public bool Apocryphal { get; set; } = false;
    [BsonElement("complete")]
    public List<bool> Completed { get; set; } = new List<bool>();

    public int CompareTo(Book? other)
    {
        if (other is null) return 1;
        return this.Id.CompareTo(other.Id);
    }

    public void ResetCompleted()
    {
        this.Completed = new List<bool>();
        if (this.Chapters > 0)
        {
            for (var i=0; i < this.Chapters; i++)
            {
                this.Completed.Add(false);
            }
        }
    }
}
