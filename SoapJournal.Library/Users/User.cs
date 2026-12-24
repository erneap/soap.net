using System.Collections;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using SoapJournal.Library.Exceptions;

namespace SoapJournal.Library.Users;

public class User : IComparable<User>
{
    public string Id { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public int BadAttempts { get; set; } = 0;
    public DateTime PasswordExpires { get; set; } = new DateTime(0);
    public Name Name { get; set; } = new Name();
    public ResetToken ResetToken { get; set; } = new ResetToken();
    public List<SecurityQuestion> SecurityQuestions { get; set; }
        = new List<SecurityQuestion>();
    public bool Administrator { get; set; } = false;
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
            if (Regex.Match(passwd.Substring(i, 1), @"[a-z]").Success)
            {
                lower++;
            } else if (Regex.Match(passwd.Substring(i, 1), @"[A-Z]").Success)
            {
                upper++;
            } else if (Regex.Match(passwd.Substring(i,1), @"[0-9]").Success)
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

    /// <summary>
    /// This routine will replace the necessary property of this class based
    /// on the field (property name) and value.  The value, given as a string
    /// is converted as necessary for the type of data.
    /// </summary>
    /// <param name="field">
    /// The string value to designate the property to change.
    /// </param>
    /// <param name="value">
    /// The string value to set the property with.
    /// </param>
    /// <exception cref="Exception">
    /// A exception is thrown for field that doesn't correspong to a known 
    /// property
    /// </exception>
    public void UpdateUser(string field, string value)
    {
        switch (field.ToLower())
        {
            case "email":
            case "emailaddress":
                this.Email = value;
                break;
            case "password":
                this.SetPassword(value);
                break;
            case "unlock":
                this.BadAttempts = 0;
                break;
            case "mustchange":
                this.BadAttempts = -1;
                break;
            case "first":
            case "firstname":
                this.Name.First = value;
                break;
            case "middle":
            case "middlename":
                this.Name.Middle = value;
                break;
            case "last":
            case "lastname":
                this.Name.Last = value;
                break;
            case "admin":
            case "administrator":
                this.Administrator = (value.ToLower().Equals("true"));
                break;
            case "fontsize":
                this.Preferences.FontSize = Convert.ToInt32(value);
                break;
            case "plan":
            case "planid":
                this.Preferences.PlanId = value;
                break;
            case "translation":
            case "translationid":
                this.Preferences.TranslationId = value;
                break;
            case "start":
            case "startdate":
                if (DateTime.TryParseExact(value, "yyyy-MM-dd", 
                CultureInfo.InvariantCulture, DateTimeStyles.None, 
                out DateTime startdate))
                {
                    this.Preferences.StartDate = startdate;
                }
                break;
            default:
                throw new Exception("unknown field");
        }
    }
}
