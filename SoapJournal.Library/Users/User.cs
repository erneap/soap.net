using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SoapJournal.Library.Exceptions;

namespace SoapJournal.Library.Users;

public class User : IComparable<User>
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; } = "";

    [BsonElement("EMail")]
    public string Email { get; set; } = "";

    [BsonElement("Password")]
    public string Password { get; set; } = "";

    [BsonElement("BadAttempts")]
    public int BadAttempts { get; set; } = 0;

    [BsonElement("PasswordExpires")]
    public DateTime PasswordExpires { get; set; } = new DateTime(0);

    [BsonElement("Name")]
    public Name Name { get; set; } = new Name();

    [BsonElement("ResetToken")]
    public ResetToken ResetToken { get; set; } = new ResetToken();

    [BsonElement("SecurityQuestions")]
    public List<SecurityQuestion> SecurityQuestions { get; set; }
        = new List<SecurityQuestion>();
    
    [BsonElement("Administrator")]
    public bool Administrator { get; set; } = false;

    [BsonElement("Preferences")]
    public Preferences Preferences { get; set; } = new Preferences();

    /// <summary>
    /// This method is used to check a proposed password for length, number
    /// of lowercase, uppercase, and number characters.  It must be at least
    /// 12 characters in length and have at least 2 lower, upper and numeric
    /// characters.
    /// </summary>
    /// <param name="passwd">A string value for the proposed new password</param>
    /// <exception cref="PasswordException">
    /// This is thrown if any of the minimum factor fails.
    /// </exception>
    public void SetPassword(string passwd)
    {
        var length = passwd.Length;
        var lower = 0;
        var upper = 0;
        var number = 0;
        var other = 0;
        for (int i=0; i < passwd.Length; i++)
        {
            if (Regex.Match(passwd.Substring(i, 1), @"a-z").Success)
            {
                lower++;
            } else if (Regex.Match(passwd.Substring(i, 1), @"A-Z").Success)
            {
                upper++;
            } else if (Regex.Match(passwd.Substring(i,1), @"0-9").Success)
            {
                number++;
            } else
            {
                other++;
            }
        }
        var sb = new StringBuilder();
        if (length < 12)
        {
            sb.Append("Must be at least 12 characters");
        }
        if (lower < 2)
        {
            if (sb.ToString() != "")
            {
                sb.Append(", ");
            }
            sb.Append("Minimum 2 Lowercase");
        }
        if (upper < 2)
        {
            if (sb.ToString() != "")
            {
                sb.Append(", ");
            }
            sb.Append("Minimum 2 Uppercase");
        }
        if (number < 2)
        {
            if (sb.ToString() != "")
            {
                sb.Append(", ");
            }
            sb.Append("Minimum 2 Numbers");
        }
        if (sb.ToString().Length > 0)
        {
            throw new PasswordException(sb.ToString());
        }

        // create SHA384 hash of new password
        string hashPwd = BCrypt.Net.BCrypt.HashPassword(passwd);
        bool isValid = BCrypt.Net.BCrypt.Verify(passwd, hashPwd);
        if (isValid)
        {
            this.Password = hashPwd;
            this.PasswordExpires = DateTime.Now.AddDays(180);
        }
    }

    /// <summary>
    /// This method will check if the user authenticates correctly.  If the 
    /// password is correct, check for account locked or expired.  If not
    /// correct, add one to bad attempts
    /// </summary>
    /// <param name="passwd">A string value for a password to compare to that
    /// one stored in the object.</param>
    /// <returns>A boolean value to signify a good authentication</returns>
    /// <exception cref="PasswordException">
    /// An exception thrown to indicate which type of problem there was.
    /// </exception>
    public bool Authenticate(string passwd)
    {
        bool isValid = BCrypt.Net.BCrypt.Verify(passwd, this.Password);
        if (isValid)
        {
            if (this.BadAttempts > 2)
            {
                throw new PasswordException("Account Locked");
            }
            if (this.PasswordExpires < DateTime.Now)
            {
                throw new PasswordException("Password Expired");
            }
            this.BadAttempts = 0;
            return true;
        } else
        {
            this.BadAttempts++;
            throw new PasswordException("Account Mismatch");
        }
    }

    /// <summary>
    /// This method compares this name with another user's name, so they
    /// can be sorted
    /// </summary>
    /// <param name="other">A user object to use in comparison</param>
    /// <returns>The integer value representing its position compared to 
    /// this object, -1 for before, 1 for after.</returns>
    public int CompareTo(User? other)
    {
        if (other is null) return 1;
        return this.Name.CompareTo(other.Name);
    }
}
