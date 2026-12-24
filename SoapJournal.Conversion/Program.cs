using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Driver;
using MySqlConnector;
using SoapJournal.Library.Bible;
using SoapJournal.Library.Entries;
using SoapJournal.Library.Users;

string mongoConnectString = "mongodb://soap:zse45RDXzse45RDX@192.168.132.192:27017/?directConnection=true";
string mariadbConnectString = "Server=192.168.132.192;Port=3306;Database=soap;User ID=mariauser;Password=zse45RDXzse45RDX;";


// Convert Users from MongoDB to Mariadb (OldUsers to NewUsers)
var settings = MongoClientSettings.FromUrl(new MongoUrl(mongoConnectString));
var userCollection = new MongoClient(settings).GetDatabase("soap").GetCollection<OldUser>("users");

await using var connection = new MySqlConnection(mariadbConnectString);
await connection.OpenAsync();

await using var tcmd = new MySqlCommand("TRUNCATE TABLE users;", connection);
await tcmd.ExecuteNonQueryAsync();

var users = await userCollection.Find<OldUser>(_ => true).ToListAsync<OldUser>();
if (!(users is null))
{
    foreach (OldUser oUser in users)
    {
        var Id = (oUser.Id is null) ? ObjectId.GenerateNewId().ToString() : oUser.Id;
        User nUser = new User
        {
            Id = Id,
            Email = oUser.Email,
            Password = oUser.Password,
            PasswordExpires = DateTime.Now.AddDays(180),
            BadAttempts = 0,
            Administrator = oUser.Administrator
        };
        nUser.Name = new Name
        {
            First = oUser.FirstName,
            Middle = oUser.MiddleName,
            Last = oUser.LastName
        };
        for (var i=0; i < 3; i++)
        {
            nUser.SecurityQuestions.Add(new SecurityQuestion
            {
                Id = i+1,
                Question = ""
            });
        }
        nUser.Preferences = new Preferences
        {
            PlanId = oUser.PlanId,
            TranslationId = oUser.TranslationId,
            StartDate = oUser.StartDate,
            FontSize = oUser.FontSize
        };

        string jsonName = JsonSerializer.Serialize(nUser.Name);
        string jsonReset = JsonSerializer.Serialize(nUser.ResetToken);
        string jsonQuestions = JsonSerializer.Serialize(nUser.SecurityQuestions);
        string jsonPreferences = JsonSerializer.Serialize(nUser.Preferences);

        await using var insertCmd = new MySqlCommand(
            "INSERT INTO users (Id, Email, Password, PasswordExpires, "
            + "BadAttempts, Name, ResetToken, SecurityQuestions, Administrator, "
            + "Preferences) VALUES (@id, @email, @passwd, @pwExp, @bad, @name, "
            + "@reset, @questions, @admin, @prefs);", connection
        );
        insertCmd.Parameters.AddWithValue("@id", nUser.Id);
        insertCmd.Parameters.AddWithValue("@email", nUser.Email);
        insertCmd.Parameters.AddWithValue("@passwd", nUser.Password);
        insertCmd.Parameters.AddWithValue("@pwExp", nUser.PasswordExpires);
        insertCmd.Parameters.AddWithValue("@bad", nUser.BadAttempts);
        insertCmd.Parameters.AddWithValue("@name", jsonName);
        insertCmd.Parameters.AddWithValue("@reset", jsonReset);
        insertCmd.Parameters.AddWithValue("@questions", jsonQuestions);
        insertCmd.Parameters.AddWithValue("@admin", nUser.Administrator);
        insertCmd.Parameters.AddWithValue("@prefs", jsonPreferences);
        await insertCmd.ExecuteNonQueryAsync();
    }
}

// Convert user entries
var entriesCollection = new MongoClient(settings).GetDatabase("soap").GetCollection<EntryList>("entries");

await using var ecmd = new MySqlCommand("TRUNCATE TABLE entries;", connection);
await ecmd.ExecuteNonQueryAsync();

var entryLists = await entriesCollection.Find<EntryList>(_ => true).ToListAsync();
if (!(entryLists is null))
{
    Console.WriteLine("Lists = " + entryLists.Count);
    foreach (EntryList list in entryLists)
    {
        foreach (Entry item in list.Entries)
        {
            string jsonEntry = JsonSerializer.Serialize(item);
            await using var insertCmd = new MySqlCommand(
                "INSERT INTO entries (Id, UserId, EntryDate, Entry) VALUES "
                + "(@id, @user, @date, @entry);", connection
            );
            insertCmd.Parameters.AddWithValue("@id", item.Id);
            insertCmd.Parameters.AddWithValue("@user", list.UserId);
            insertCmd.Parameters.AddWithValue("@date", item.EntryDate);
            insertCmd.Parameters.AddWithValue("@entry", jsonEntry);
            await insertCmd.ExecuteNonQueryAsync();
        }
    }
}

// convert bible book data
var booksCollection = new MongoClient(settings).GetDatabase("soap").GetCollection<Book>("biblebooks");

await using var bcmd = new MySqlCommand("TRUNCATE TABLE books;", connection);
await bcmd.ExecuteNonQueryAsync();

var books = await booksCollection.Find<Book>(_ => true).ToListAsync();
if (!(books is null))
{
    foreach (Book item in books)
    {
        await using var insertCmd = new MySqlCommand(
            "INSERT INTO books (Id, abbrev, title, chapters, testament, apocryphal) VALUES "
            + "(@id, @abbrev, @title, @chp, @test, @ap);", connection
        );
        insertCmd.Parameters.AddWithValue("@id", item.Id);
        insertCmd.Parameters.AddWithValue("@abbrev", item.Abbrev);
        insertCmd.Parameters.AddWithValue("@title", item.Title);
        insertCmd.Parameters.AddWithValue("@chp", item.Chapters);
        insertCmd.Parameters.AddWithValue("@test", item.Testament);
        insertCmd.Parameters.AddWithValue("@ap", item.Apocryphal);
        await insertCmd.ExecuteNonQueryAsync();
    }
}

// convert bible translations data
var transCollection = new MongoClient(settings).GetDatabase("soap").GetCollection<Translation>("translations");

await using var trcmd = new MySqlCommand("TRUNCATE TABLE translations;", connection);
await trcmd.ExecuteNonQueryAsync();

var translations = await transCollection.Find<Translation>(_ => true).ToListAsync();
if (!(translations is null))
{
    foreach (Translation item in translations)
    {
        await using var insertCmd = new MySqlCommand(
            "INSERT INTO translations (id, Abbreviation, Title) VALUES "
            + "(@id, @abbrev, @title);", connection
        );
        insertCmd.Parameters.AddWithValue("@id", item.Id);
        insertCmd.Parameters.AddWithValue("@abbrev", item.Abbreviation);
        insertCmd.Parameters.AddWithValue("@title", item.Title);
        await insertCmd.ExecuteNonQueryAsync();
    }
}

// convert bible translations data
var planCollection = new MongoClient(settings).GetDatabase("soap").GetCollection<Plan>("plans");

await using var pcmd = new MySqlCommand("TRUNCATE TABLE plans;", connection);
await pcmd.ExecuteNonQueryAsync();

var plans = await planCollection.Find<Plan>(_ => true).ToListAsync();
if (!(plans is null))
{
    foreach (Plan item in plans)
    {
        string jsonMonths = JsonSerializer.Serialize(item.Months);
        await using var insertCmd = new MySqlCommand(
            "INSERT INTO plans (id, Name, Type, Months) VALUES "
            + "(@id, @name, @type, @months);", connection
        );
        insertCmd.Parameters.AddWithValue("@id", item.Id);
        insertCmd.Parameters.AddWithValue("@name", item.Name);
        insertCmd.Parameters.AddWithValue("@type", item.Type);
        insertCmd.Parameters.AddWithValue("@months", jsonMonths);
        await insertCmd.ExecuteNonQueryAsync();
    }
}

await connection.CloseAsync();