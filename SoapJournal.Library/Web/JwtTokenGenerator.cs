using System;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SoapJournal.Library.Exceptions;

namespace SoapJournal.Library.Web;

/// <summary>
/// 
/// </summary>
public class JwtTokenGenerator
{
    /// <summary>
    /// This method will be used to create a JsonWebToken for API method
    /// authentication and authorization.
    /// </summary>
    /// <param name="userID">
    /// The user's identifier given in the database.
    /// </param>
    /// <param name="email">
    /// The user's email address from the user record.
    /// </param>
    /// <param name="role">
    /// the string value for either user or administrator.
    /// </param>
    /// <returns>
    /// The string value which is the compact JWT in string form.
    /// </returns>
    /// <exception cref="TokenException">
    /// Given to signify a problem with JWT creation.
    /// </exception>
    public string CreateToken(string userID, string email, string role)
    {
        // create credentials from a 32 character (256 bit) secret key stored
        // in the environmental variables.
        var secretKey = Environment.GetEnvironmentVariable("JWT_SECRET");
        if (secretKey is null)
        {
            throw new TokenException("No secret key");
        }
        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(securityKey, 
            SecurityAlgorithms.HmacSha256);

        // define the token's payload expiration date and other metadata
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userID),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            }),
            Expires = DateTime.UtcNow.AddHours(1),
            Issuer = "https://soapjournal.org",
            Audience = "https://soapjournal.org/api",
            SigningCredentials = credentials
        };

        // create and return the compact JWT string
        var handler = new JsonWebTokenHandler();
        return handler.CreateToken(tokenDescriptor);
    }
}
