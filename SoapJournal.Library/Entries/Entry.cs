using System;
using System.Globalization;
using Microsoft.AspNetCore.Http.HttpResults;
using MongoDB.Bson.Serialization.Attributes;

namespace SoapJournal.Library.Entries;

/// <summary>
/// This class definition describes a SOAP Entry in the database.
/// </summary>
public class Entry : IComparable<Entry>
{
    [BsonElement("id")]
    public string Id { get; set; } = "new";
    [BsonElement("entryDate")]
    public DateTime EntryDate { get; set; } = new DateTime(0);
    [BsonElement("title")]
    public string Title { get; set; } = "";
    [BsonElement("scripture")]
    public string Scripture { get; set; } = "";
    [BsonElement("observations")]
    public string Observations { get; set; } = "";
    [BsonElement("application")]
    public string Application { get; set; } = "";
    [BsonElement("prayer")]
    public string Prayer { get; set; } = "";
    [BsonElement("read")]
    public bool Read { get; set; } = false;

    /// <summary>
    /// This method will be used in sorting SOAP entries by comparing the date
    /// of the entry with another entry date.
    /// </summary>
    /// <param name="other">A SOAP Entry object to compare against.</param>
    /// <returns>A integer value for this objects relative position to the other.</returns>
    public int CompareTo(Entry? other)
    {
        if (other is null) return 1;
        return this.EntryDate.CompareTo(other.EntryDate);
    }

    /// <summary>
    /// This method will be used to see if this object should be used for the
    /// identifier given.
    /// </summary>
    /// <param name="id">A string value to check against this object's id</param>
    /// <returns>A boolean value to use this object.</returns>
    public bool UseEntry(string id)
    {
        return this.Id.ToLower().Equals(id.ToLower());
    }

    public bool UseEntry(DateTime date)
    {
        return (this.EntryDate.Year == date.Year && this.EntryDate.Month == date.Month
            && this.EntryDate.Day == date.Day);
    }

    public void Update(string field, string value)
    {
        switch (field.ToLower())
        {
            case "date":
            case "entrydate":
                DateTime eDate = new DateTime(0);
                string format = "yyyy-MM-dd";
                try {
                    DateTime.TryParseExact(value, format, CultureInfo.InvariantCulture, 
                        DateTimeStyles.None, out eDate);
                    this.EntryDate = eDate;
                } catch (Exception e)
                {
                    throw e;
                }
                break;
            case "title":
                this.Title = value;
                break;
            case "scripture":
                this.Scripture = value;
                break;
            case "observations":
                this.Observations = value;
                break;
            case "application":
                this.Application = value;
                break;
            case "prayer":
                this.Prayer = value;
                break;
            case "read":
                this.Read = (value.ToLower().Equals("true"));
                break;
            default:
                throw new Exception("Unknown field");
        }
    }
}
