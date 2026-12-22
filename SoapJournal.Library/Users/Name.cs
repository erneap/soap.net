using System;
using System.Text.Json;

namespace SoapJournal.Library.Users;

public class Name
{
    public string First { get; set; } = "";
    public string? Middle { get; set; }
    public string Last { get; set; } = "";

    public Name()
    {
        this.First = "";
        this.Middle = null;
        this.Last = "";
    }

    public Name(string first, string? middle, string last)
    {
        this.First = first;
        this.Middle = middle;
        this.Last = last;
    }

    public Name(string jsonstr)
    {
        var name = JsonSerializer.Deserialize<Name>(jsonstr);
        if (name != null)
        {
            this.First = name.First;
            this.Middle = name.Middle;
            this.Last = name.Last;
        }
    }

    public override string ToString()
    {
        if (this.Middle != null)
        {
            return this.First + " " + this.Middle.Substring(0,1) + ". " + this.Last;
        }
        return this.First + " " + this.Last;
    }

    public string LastFirstString()
    {
        if (this.Middle != null)
        {
            return this.Last + ", " + this.First + " " + this.Middle.Substring(0,1);
        }
        return this.Last + ", " + this.First;
    }

    public int CompareTo(Name? other)
    {
        if (other is null) return 1;
        if (this.Last.Equals(other.Last))
        {
            if (this.First.Equals(other.First))
            {
                if (this.Middle is null)
                {
                    return 1;
                } else if (other.Middle is null)
                {
                    return -1;
                } else
                {
                    return this.Middle.CompareTo(other.Middle);
                }
            }
            return this.First.CompareTo(other.First);
        }
        return this.Last.CompareTo(other.Last);
    }
}
