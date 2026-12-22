using System;

namespace SoapJournal.Library.Users;

public class UserDB
{
    public string Id { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public int BadAttempts { get; set; } = 0;
    public DateTime PasswordExpires { get; set; } = new DateTime(0);
    public string Name { get; set; } = "";
    public string ResetToken { get; set; } = "";
    public string SecurityQuestions { get; set; } = "";
    public bool Administrator { get; set; } = false;
    public string Preferences { get; set; } = "";
}
