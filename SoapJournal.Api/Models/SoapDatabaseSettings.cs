using System;

namespace SoapJournal.Api.Models;

public class SoapDatabaseSettings
{
    public string ConnectionString { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
    public string EntriesCollection { get; set; } = null!;
}
