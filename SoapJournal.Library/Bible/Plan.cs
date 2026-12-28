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
    public string Type { get; set; } = "bydate";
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

    /// <summary>
    /// This method is used to create empty Reading Plan months based on the
    /// type of reading plan being created, circular (over a period of days)
    /// or bydate (over a year, minus leap day).
    /// </summary>
    /// <param name="days">
    /// The optional integer value for the number of days in a circular plan.
    /// </param>
    public void CreateMonths(int? days)
    {
        if (this.Type is null)
        {
            this.Type = "bydate";
        }
        switch (this.Type.ToLower())
        {
            case "circular":
                int iDays = 365;
                if (days is not null)
                {
                    iDays = (int) days;
                }
                this.CreateCircular(iDays);
                break;
            default:
                this.CreateByDate();
                break;
        }
    }

    /// <summary>
    /// This private method will ensure all 12 months are created and the 
    /// month's required days are present.
    /// </summary>
    private void CreateByDate()
    {
        int[] monthDays = [ 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 ];
        this.Months.Sort();
        // ensure the month is present in the plan, and that it has its 
        // required number of days in that month.
        for (int m=0; m < 12; m++)
        {
            // check if month exists
            int monthID = -1;
            for (int ch = 0; ch < 12 && monthID < 0; ch++)
            {
                if (this.Months[ch].Month == m+1)
                {
                    monthID = ch;
                }
            }
            if (monthID < 0)
            {
                monthID = this.Months.Count;
                this.Months.Add(new PlanMonth
                {
                    Month = m+1
                });
            }
            int mDays = monthDays[m];
            this.Months[monthID].Days.Sort(); 
            if (this.Months[monthID].Days.Count < mDays)
            {
                // ensure each day for this month is present or create it.
                for (int md=0; md < mDays; md++) {
                    bool found = false;
                    for (int d=0; d < this.Months[monthID].Days.Count && !found; d++)
                    {
                        if (this.Months[monthID].Days[d].Id == md+1)
                        {
                            found = true;
                        }
                    }
                    if (!found)
                    {
                        this.Months[monthID].Days.Add(new PlanDay
                        {
                            Id = md+1
                        });
                    }
                }
            } else if (this.Months[monthID].Days.Count > mDays)
            {
                // remove extra days from end of list,
                while (this.Months[monthID].Days.Count > mDays)
                {
                    this.Months[monthID].Days.RemoveAt(
                        this.Months[monthID].Days.Count - 1);
                }

                // then renumber from one
                for (int d=0; d < this.Months[monthID].Days.Count; d++)
                {
                    this.Months[monthID].Days[d].Id = d+1;
                }
            }
        }
    }

    /// <summary>
    /// This method will create a circular plan in a single month as its
    /// collection point for all the days. it will add or remove days
    /// as needed.
    /// </summary>
    /// <param name="days">
    /// The integer value for the number of the days in the plan
    /// </param>
    private void CreateCircular(int days)
    {
        if (this.Months.Count == 0)
        {
            this.Months.Add(new PlanMonth
            {
                Month = 1
            });
        }
        if (this.Months.Count > 1)
        {
            while (this.Months.Count > 1)
            {
                this.Months.RemoveAt(1);
            }
        }
        for (int i = this.Months[0].Days.Count; i < days; i++)
        {
            this.Months[0].Days.Add(new PlanDay
            {
                Id = i + 1
            });
        }
    }

    public void Update(string field, string value, int? month, int? day, int? reading)
    {
        switch (field.ToLower())
        {
            case "name":
            case "title":
                this.Name = value;
                break;
            case "type":
            case "plantype":
                this.Type = value.ToLower();
                switch (this.Type)
                {
                    case "circular":
                        this.CreateCircular(365);
                        break;
                    default:
                        this.CreateByDate();
                        break;
                }
                break;
            default:
                bool found = false;
                for (int i=0; i < this.Months.Count && !found; i++)
                {
                    if (this.Months[i].Month == month)
                    {
                        found = true;
                        this.Months[i].Update(field, value, day, reading);
                    }
                }
                break;
        }
    }
}
