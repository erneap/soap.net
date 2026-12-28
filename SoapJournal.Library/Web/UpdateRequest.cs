using System;

namespace SoapJournal.Library.Web;

public class UpdateRequest
{
    public string Id { get; set; } = "";
    public string? OptionalId {get; set; }
    public string Field { get; set; } = "";
    public string Value { get; set; } = "";
}
