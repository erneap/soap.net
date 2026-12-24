using System;

namespace SoapJournal.Library.Web;

public class LoginRequest
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}
