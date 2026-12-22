using System;
using MongoDB.Bson.Serialization.Attributes;

namespace SoapJournal.Library.Entries;

[BsonIgnoreExtraElements]
public class EntryList
{
    [BsonElement("id")]
    public string? Id { get; set; } = "";
    [BsonElement("userID")]
    public string? UserId { get; set; } = "";
    [BsonElement("year")]
    public int Year { get; set; } = 0;
    [BsonElement("entries")]
    public List<Entry> Entries { get; set; } = new List<Entry>();

}
