namespace SoapJournal.Library.Users;

/// <summary>
/// This class definition will contain the preference of a soap user for the 
/// type of access, the bible translation, their study plan identifier,
/// the font size they need for visibility, and the start date for the reading
/// plan they are using.
/// </summary>
public class Preferences
{
    public string? PlanId { get; set; }
    public string? TranslationId { get; set; }
    public int FontSize { get; set; } = 10;
    public DateTime StartDate { get; set; } = new DateTime(0);
}
