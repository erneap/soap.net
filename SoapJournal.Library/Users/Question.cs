using System;

namespace SoapJournal.Library.Users;

public class Question: IComparable<Question>
{
    public int Id { get; set; } = 0;
    public string question { get; set; } = "";

    public int CompareTo(Question? other)
    {
        if (other is null) return 1;
        return this.Id.CompareTo(other.Id);
    }
}
