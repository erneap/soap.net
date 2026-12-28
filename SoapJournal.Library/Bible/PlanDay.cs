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
    private void AddReading()
    {
        var bFound = false;
        var last = -1;
        for (var i=0; i < this.Readings.Count && !bFound; i++)
        {
            if (last < this.Readings[i].Id)
            {
                last = this.Readings[i].Id;
            }
        }
        if (!bFound)
        {
            PlanReading reading = new PlanReading
            {
                Id = last + 1,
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

    private void MoveReading(int id, string direction)
    {
        var pos = -1;
        for (var i=0; i < this.Readings.Count && pos < 0; i++)
        {
            if (this.Readings[i].Id == id)
            {
                pos = i;
            }
        }
        int other = -1;
        int otherread = -1;
        if (direction.Substring(0,1).ToLower() == "d")
        {
            otherread = -1;
            if (pos < this.Readings.Count - 1)
            {
                otherread = pos + 1;
            }
            if (otherread >= 0)
            {
                other = this.Readings[otherread].Id;
            }
        } else
        {
            otherread = -1;
            if (pos > 0)
            {
                otherread = pos - 1;
            }
            if (otherread >= 0)
            {
                other = this.Readings[otherread].Id;
            }
        }
        if (other >= 0)
        {
            this.Readings[pos].Id = other;
            this.Readings[otherread].Id = id;
            this.Readings.Sort();
        }
    }

    /// <summary>
    /// This method will remove a reading from the plan day by its identifier.
    /// </summary>
    /// <param name="id">The identifier for the reading</param>
    private void DeleteReading(int id)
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

    public void UpdateDay(string field, string value, int? reading)
    {
        switch (field.ToLower())
        {
            case "addreading":
                this.AddReading();
                break;
            case "deletereading":
                this.DeleteReading(Convert.ToInt32(value));
                break;
            case "movereading":
                if (reading is not null)
                {
                    this.MoveReading((int)reading, value);
                }
                break;
            default:
                bool found = false;
                for (int i=0; i < this.Readings.Count && !found; i++)
                {
                    if (this.Readings[i].Id == reading)
                    {
                        found = true;
                        this.Readings[i].Update(field, value);
                    }
                }
                break;
        }
    }
}
