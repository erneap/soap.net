using System;

namespace SoapJournal.Library.Web;

public class UpdateUserRequest
{
    public string Id { get; set; } = "";
    public string Field { get; set; } = "";
    public string Value { get; set; } = "";
}
