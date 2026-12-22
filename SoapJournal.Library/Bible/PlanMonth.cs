using System;
using MongoDB.Bson.Serialization.Attributes;

namespace SoapJournal.Library.Bible;

public class PlanMonth : IComparable<PlanMonth>
{
    [BsonElement("month")]
    public int Month { get; set; } = 0;
    [BsonElement("days")]
    public List<PlanDay> Days { get; set; } = new List<PlanDay>();

    /// <summary>
    /// This method is used to sort plan months within the plan.
    /// </summary>
    /// <param name="other">Another PlanMonth to compare against</param>
    /// <returns>An integer value to state its relative position.</returns>
    public int CompareTo(PlanMonth? other)
    {
        if (other is null) return 1;
        return this.Month.CompareTo(other.Month);
    }

    /// <summary>
    /// This method is used to add or update a day of the month with the list
    /// of readings provided.
    /// </summary>
    /// <param name="day">The integer value for the day of the month</param>
    /// <param name="readings">A list of readings for this day.</param>
    public void SetDay(int day, List<PlanReading> readings)
    {
        var bFound = false;
        for (var i=0; i < this.Days.Count && !bFound; i++)
        {
            if (this.Days[i].Id == day)
            {
                bFound = true;
                foreach (PlanReading reading in readings)
                {
                    this.Days[i].AddReading(
                        reading.Id,
                        reading.Book,
                        reading.Chapter,
                        reading.StartingVerse,
                        reading.EndingVerse
                    );
                }
            }
        }
        if (!bFound)
        {
            PlanDay pd = new PlanDay
            {
                Id = day,
                Readings = readings
            };
            this.Days.Add(pd);
            this.Days.Sort();
        }
    }

    public void DeleteDay(int day)
    {
        var pos = -1;
        for (var i=0; i < this.Days.Count && pos < 0; i++)
        {
            if (this.Days[i].Id == day)
            {
                pos = i;
            }
        }
        if (pos >= 0)
        {
            this.Days.RemoveAt(pos);
        }
        this.Days.Sort();
    }
}
