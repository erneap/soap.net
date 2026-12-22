using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SoapJournal.Library.Bible;

[BsonIgnoreExtraElements]
public class Plan : IComparable<Plan>
{
    [BsonElement("id")]
    public string? Id { get; set; } = "";
    [BsonElement("name")]
    public string Name { get; set; } = "";
    [BsonElement("type")]
    public string? Type { get; set; } = "bydate";
    [BsonElement("months")]
    public List<PlanMonth> Months { get; set; } = new List<PlanMonth>();

    /// <summary>
    /// This method is used in sorting plans
    /// </summary>
    /// <param name="other">Another Plan object to compare with.</param>
    /// <returns>An integer value for the relative position.</returns>
    public int CompareTo(Plan? other)
    {
        if (other is null) return 1;
        if (this.Name.Equals(other.Name))
        {
            if (this.Type is null) return -1;
            return this.Type.CompareTo(other.Type);
        }
        return this.Name.CompareTo(other.Name);
    }
}
