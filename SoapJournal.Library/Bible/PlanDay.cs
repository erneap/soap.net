using System;
using System.Data;
using MongoDB.Bson.Serialization.Attributes;

namespace SoapJournal.Library.Bible;

public class PlanDay : IComparable<PlanDay>
{
    [BsonElement("dayOfMonth")]
    public int Id { get; set; }
    [BsonElement("readings")]
    public List<PlanReading> Readings { get; set; } = new List<PlanReading>();

    /// <summary>
    /// This method will be used to sort the plan days within a plan month.
    /// </summary>
    /// <param name="other">A plan day to compare to this one.</param>
    /// <returns>A integer value for the comparitive position</returns>
    public int CompareTo(PlanDay? other)
    {
        if (other is null) return 1;
        return this.Id.CompareTo(other.Id);
    }

    /// <summary>
    /// This method will add a new reading, or update a current one based on 
    /// identifier, with the book identiifer, chapter and any starting and
    /// ending verse markers.
    /// </summary>
    /// <param name="id">The identifier for the possible reading</param>
    /// <param name="book">The string identifier for the reading</param>
    /// <param name="chapter">The integer chapter identifier</param>
    /// <param name="start">(Optional) the verse number for the verse to
    /// start the reading</param>
    /// <param name="end">(Optional) the verse number for the verse that 
    /// ends the reading.</param>
    public void AddReading(int id, string book, int chapter, int? start, int? end)
    {
        var bFound = false;
        var last = -1;
        for (var i=0; i < this.Readings.Count && !bFound; i++)
        {
            if (this.Readings[i].Id == id)
            {
                bFound = true;
                this.Readings[i].Book = book;
                this.Readings[i].Chapter = chapter;
                this.Readings[i].StartingVerse = start;
                this.Readings[i].EndingVerse = end;
            } else
            {
                if (last < this.Readings[i].Id)
                {
                    last = this.Readings[i].Id;
                }
            }
        }
        if (!bFound)
        {
            PlanReading reading = new PlanReading
            {
                Id = last + 1,
                Book = book,
                Chapter = chapter,
                StartingVerse = start,
                EndingVerse = end
            };
            this.Readings.Add(reading);
            this.Readings.Sort();
        }
    }

    /// <summary>
    /// This method will provide a plan day reading based on its identifier or 
    /// or a null value for no reading with that identifier.
    /// </summary>
    /// <param name="id">The identifier for the possible reading</param>
    /// <returns>The PlanReading object corresponding to the identifier.</returns>
    public PlanReading? GetReading(int id)
    {
        foreach (PlanReading read in this.Readings)
        {
            if (read.Id == id)
            {
                return read;
            }
        }
        return null;
    }

    /// <summary>
    /// This method will remove a reading from the plan day by its identifier.
    /// </summary>
    /// <param name="id">The identifier for the reading</param>
    public void DeleteReading(int id)
    {
        this.Readings.Sort();
        var pos = -1;
        for (var i=0; i < this.Readings.Count && pos < 0; i++)
        {
            if (this.Readings[i].Id == id)
            {
                pos = i;
            }
        }
        if (pos >= 0)
        {
            this.Readings.RemoveAt(pos);
            pos = -1;
            for (var i=0; i < this.Readings.Count; i++)
            {
                pos++;
                this.Readings[i].Id = pos;
            }
        }
    }
}
