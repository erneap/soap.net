using System.Security.Cryptography;
using System.Text;
using SoapJournal.Library.Exceptions;

namespace SoapJournal.Library.Users;

public class ResetToken
{
    public string? TokenString { get; set; }
    public DateTime? Expires { get; set; }

    /// <summary>
    /// This method will be used to provide a random token string for password
    /// resets, along with an expiration datetime of 10 minutes after it is
    /// created.
    /// </summary>
    /// <returns>
    /// The random token string for passing as part of the password
    /// reset procedure.
    /// </returns>
    public string SetToken()
    {
        string letters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
            + "0123456789";
        
        // produce the 20-24 character stream for the token using the letters 
        // given.  
        // 1) Get a random integer between 20 and 24.
        // 2) loop for the number of characters getting a random letter from 
        //    the string and adding it to the token string.
        // 3) Set the expiration to 10 minutes after creation.
        // 4) return the token string.
        int characters = RandomNumberGenerator.GetInt32(20,25);
        var sb = new StringBuilder();

        for (int i=0; i < characters; i++)
        {
            int iChPos = RandomNumberGenerator.GetInt32(0, letters.Length);
            sb.Append(letters.Substring(iChPos, 1));
        }

        byte[] ansBytes = Encoding.UTF8.GetBytes(sb.ToString());
        byte[] ansHash = SHA384.HashData(ansBytes);
        this.TokenString = Convert.ToBase64String(ansHash);
        this.Expires = DateTime.Now.AddMinutes(10);

        return this.TokenString;
    }

    public bool CheckToken(string token)
    {
        // The token given will be checked against the stored value and the 
        // current time is compared to ensure the check is completed within
        // the time limit.
        byte[] ansBytes = Encoding.UTF8.GetBytes(token);
        byte[] ansHash = SHA384.HashData(ansBytes);
        token = Convert.ToBase64String(ansHash);
        var now = DateTime.Now;
        if (now > this.Expires)
        {
            throw new ExpiredException("10 Minutes to return token");
        }
        if (token != this.TokenString)
        {
            throw new MismatchException("Token Mismatch");
        }
        this.TokenString = null;
        this.Expires = null;
        return true;
    }
}
