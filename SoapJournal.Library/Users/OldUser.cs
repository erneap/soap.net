using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SoapJournal.Library.Users;

/// <summary>
/// This class definition defines the database user records with a mongodb
/// collection of users. This will be used to convert the old database
/// records into new records with the same data.
/// </summary>
/// 
[BsonIgnoreExtraElements]
public class OldUser
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; } = "";

    [BsonElement("email")]
    public string Email { get; set; } = "";

    [BsonElement("password")]
    public string Password { get; set; } = "";

    [BsonElement("badAttempts")]
    public int BadAttempts { get; set; } = 0;

    [BsonElement("firstName")]
    public string FirstName { get; set; } = "";

    [BsonElement("middleName")]
    [BsonIgnoreIfNull]
    public string? MiddleName { get; set; }

    [BsonElement("lastName")]
    public string LastName { get; set; } = "";

    [BsonIgnore]
    public string ResetToken { get; set; } = "";

    [BsonIgnore]
    public DateTime ResetTokenExpires { get; set; } = new DateTime(0);

    [BsonElement("administrator")]
    public bool Administrator { get; set; } = false;

    [BsonIgnoreIfNull]
    [BsonElement("planId")]
    public string? PlanId { get; set; }
    
    [BsonIgnoreIfNull]
    [BsonElement("translationId")]
    public string? TranslationId { get; set; }

    [BsonIgnoreIfNull]
    [BsonElement("fontsize")]
    public int FontSize { get; set; } = 10;

    [BsonIgnoreIfNull]
    [BsonElement("startDate")]
    public DateTime StartDate { get; set; } = new DateTime(0);
}
