using System;

namespace SoapJournal.Library.Web;

public class UpdatePlanRequest
{
    public string Id { get; set; } = "";
    public int? Month { get; set; } = -1;
    public int? Day { get; set; } = -1;
    public int? ReadingID { get; set; } = -1;
    public string Field { get; set; } = "";
    public string Value { get; set; } = "";
}
