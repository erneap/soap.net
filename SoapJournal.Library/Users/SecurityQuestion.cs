using System;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text;

namespace SoapJournal.Library.Users;

/// <summary>
/// This class definition describes a security question/answer which is applied
/// to a user for password reset using security question/answer method.
/// </summary>
public class SecurityQuestion : IComparable<SecurityQuestion>
{
    public int Id { get; set; } = 0;
    public string? Question { get; set; }
    public string? Answer { get; set; }
    public int CompareTo(SecurityQuestion? other)
    {
        if (other is null) return 1;
        return this.Id.CompareTo(other.Id);
    }

    /// <summary>
    /// This method is used to set the answer value from the string value 
    /// provided by the user to a hashed base64 string stored for comparison.
    /// </summary>
    /// <param name="answer">The string unencrypted value for the answer</param>
    /// <exception cref="Exception">
    /// A possible exception given for an empty value.
    /// </exception>
    public void SetAnswer(string answer)
    {
        if (answer == "") throw new Exception("Answer can't be blank");

        // encrypt the answer using a SHA384 hash to a base64 string value
        byte[] ansBytes = Encoding.UTF8.GetBytes(answer);
        byte[] ansHash = SHA384.HashData(ansBytes);
        this.Answer = Convert.ToBase64String(ansHash);
    }

    /// <summary>
    /// This method is used to confirm the provided string answer is the same 
    /// as that stored for this security question.  It hashes the answer 
    /// provided then performs a comparison
    /// </summary>
    /// <param name="answer">A string value of a proposed answer</param>
    /// <returns>A boolean value to signify whether the value given is the
    /// same as that stored.</returns>
    /// <exception cref="Exception">
    /// A possible exception given for an empty value
    /// </exception>
    public bool CheckAnswer(string answer)
    {
        if (answer == "") throw new Exception("Answer can't be blank");

        // encrypt the answer using a SHA384 hash to a base64 string value
        byte[] ansBytes = Encoding.UTF8.GetBytes(answer);
        byte[] ansHash = SHA384.HashData(ansBytes);
        if (this.Answer is null) return false;
        return this.Answer.Equals(Convert.ToBase64String(ansHash));
    }
}
