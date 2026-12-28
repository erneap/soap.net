using System;

namespace SoapJournal.Library.Web;

public class CreatePlanRequest
{
    public string Name { get; set; } = "";
    public string Type { get; set; } = "bydate";
    public int? Days { get; set; }
}
