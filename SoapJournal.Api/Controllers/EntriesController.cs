using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using SoapJournal.Api.Data;
using SoapJournal.Library.Entries;
using SoapJournal.Library.Web;

namespace SoapJournal.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EntriesController(AppDBContext context) : ControllerBase
    {
        /// <summary>
        /// This method will provide all SOAP entries for all users within 
        /// the database
        /// </summary>
        /// <returns>
        /// A list of all entries for all users in the database
        /// </returns>
        [HttpGet]
        public async Task<ActionResult<List<Entry>>> GetAllEntries()
        {
            List<Entry> answer = new List<Entry>();
            var list = await context.entries.ToListAsync();
            if (!(list is null))
            {
                foreach (EntryDB item in list)
                {
                    if (!(item.Entry is null))
                    {
                        var entry = JsonSerializer.Deserialize<Entry>(item.Entry);
                        if (!(entry is null))
                        {
                            answer.Add(entry);
                        }
                    }
                }
            }
            answer.Sort();
            return answer;
        }

        /// <summary>
        /// This method will provide a list of all entries for a single user.
        /// </summary>
        /// <param name="user">
        /// A string value for the user's identifier
        /// </param>
        /// <returns>
        /// A list of all entries for a single user.
        /// </returns>
        [HttpGet("user/{user}")]
        public async Task<ActionResult<List<Entry>>> GetEntries(string user)
        {
            List<Entry> answer = new List<Entry>();
            var list = await context.entries
                .Where(u => u.UserId == user).ToListAsync();
            if (!(list is null))
            {
                foreach (EntryDB item in list)
                {
                    if (!(item.Entry is null))
                    {
                        var entry = JsonSerializer.Deserialize<Entry>(item.Entry);
                        if (!(entry is null))
                        {
                            answer.Add(entry);
                        }
                    }
                }
            }
            answer.Sort();
            return answer;
        }

        /// <summary>
        /// This method will provide a list of entries for a user within a 
        /// selected year.
        /// </summary>
        /// <param name="user">
        /// An string value for the user's identifier.
        /// </param>
        /// <param name="year">
        /// An integer value for the year needed.
        /// </param>
        /// <returns>
        /// A list of all entries for a single user and year.
        /// </returns>
        [HttpGet("year/{user}/{year}")]
        public async Task<ActionResult<List<Entry>>> GetEntries(string user, int year)
        {
            List<Entry> answer = new List<Entry>();
            DateTime start = new DateTime(year, 1, 1);
            DateTime end = new DateTime(year + 1, 1, 1);
            var list = await context.entries
                .Where(u => u.UserId == user && u.EntryDate >= start && u.EntryDate < end).ToListAsync();
            if (!(list is null))
            {
                foreach (EntryDB item in list)
                {
                    if (!(item.Entry is null))
                    {
                        var entry = JsonSerializer.Deserialize<Entry>(item.Entry);
                        if (!(entry is null))
                        {
                            answer.Add(entry);
                        }
                    }
                }
            }
            answer.Sort();
            return answer;
        }

        /// <summary>
        /// This method will provide a list of entries for a user between two
        /// dates.  The dates are inclusive.
        /// </summary>
        /// <param name="user">
        /// A string value for the user's identifier.
        /// </param>
        /// <param name="start">
        /// A string value for the start date in the format YYYY-MM-DD.
        /// </param>
        /// <param name="end">
        /// A string value for the end date in the format YYYY-MM-DD.
        /// </param>
        /// <returns>
        /// A list of all entries for a user between the two dates.
        /// </returns>
        [HttpGet("dates/{user}/{start}/{end}")]
        public async Task<ActionResult<List<Entry>>> GetEntriesByDate(string user, string start, string end)
        {
            List<Entry> answer = new List<Entry>();
            DateTime startDate = new DateTime(0);
            DateTime endDate = new DateTime(0);

            string format = "yyyy-MM-dd";
            DateTime.TryParseExact(start, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate);
            DateTime.TryParseExact(end, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out endDate);

            var list = await context.entries
                .Where(u => u.UserId == user && u.EntryDate >= startDate && u.EntryDate < endDate).ToListAsync();
            if (!(list is null))
            {
                foreach (EntryDB item in list)
                {
                    if (!(item.Entry is null))
                    {
                        var entry = JsonSerializer.Deserialize<Entry>(item.Entry);
                        if (!(entry is null))
                        {
                            answer.Add(entry);
                        }
                    }
                }
            }
            answer.Sort();
            return answer;
        }

        /// <summary>
        /// This method will provide a single entry based on its identifier.
        /// </summary>
        /// <param name="id">
        /// The string value for the entry's identifier.
        /// </param>
        /// <returns>
        /// A entry object that uses the identifier given.
        /// </returns>
        [HttpGet("entry/{id}")]
        public async Task<ActionResult<Entry>> GetEntry(string id)
        {
            Entry answer = new Entry();

            var list = await context.entries
                .Where(u => u.Id == id).ToListAsync();
            if (!(list is null))
            {
                foreach (EntryDB item in list)
                {
                    if (!(item.Entry is null))
                    {
                        var entry = JsonSerializer.Deserialize<Entry>(item.Entry);
                        if (!(entry is null))
                        {
                            answer = entry;
                        }
                    }
                }
            }
            return answer;
        }

        /// <summary>
        /// This method create a semi-empty entry in the database for a user
        /// and date.  It will error if the date is already present in the
        /// database.  All dates are converted to midnight of the date given.
        /// </summary>
        /// <param name="req">
        /// A NewEntryRequest object with the user's identiifer and the 
        /// date for the entry.
        /// </param>
        /// <returns>
        /// An entry object for the empty entry.
        /// </returns>
        [HttpPost]
        public async Task<ActionResult<Entry>> CreateEntry(
            [FromBody] NewEntryRequest req)
        {
            var entryDate = new DateTime(req.EntryDate.Year, 
                req.EntryDate.Month, req.EntryDate.Day);
            var dentry = await context.entries.Where(
                x => x.UserId == req.UserID && x.EntryDate == entryDate)
                .FirstOrDefaultAsync();
            if (dentry is null)
            {
                // this indicates the no entry is present for the date given.
                EntryDB newEntry = new EntryDB
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    UserId = req.UserID,
                    EntryDate = entryDate
                };
                Entry nEntry = new Entry
                {
                    Id = newEntry.Id,
                    EntryDate = entryDate
                };
                newEntry.Entry = JsonSerializer.Serialize(nEntry);
                await context.entries.AddAsync(newEntry);
                await context.SaveChangesAsync();
                return Ok(nEntry);
            }
            return BadRequest("Entry already exists");
        }

        /// <summary>
        /// This method is used to update an entry field based on what the
        /// field and value are passed.
        /// </summary>
        /// <param name="req">
        /// An update request object with entry identifier, plus
        /// the field and value for the update
        /// </param>
        /// <returns>
        /// A replacement entry object for the entry requested.
        /// </returns>
        [HttpPut]
        public async Task<ActionResult<Entry>> UpdateEntry(UpdateRequest req)
        {
            var dentry = await context.entries.Where(x => x.Id == req.Id)
                .FirstOrDefaultAsync();
            if (dentry is not null && dentry.Entry is not null)
            {
                var sentry = JsonSerializer.Deserialize<Entry>(dentry.Entry);
                if (sentry is not null)
                {
                    try
                    {
                        sentry.Update(req.Field, req.Value);
                    } catch (Exception e)
                    {
                        return BadRequest(e.Message);
                    }
                    dentry.EntryDate = new DateTime(sentry.EntryDate.Ticks);
                    dentry.Entry = JsonSerializer.Serialize(sentry);
                    await context.SaveChangesAsync();
                    return Ok(sentry);
                }
            }
            return BadRequest("Entry not found");
        }

        /// <summary>
        /// This method is used to remove an entry from the database.
        /// </summary>
        /// <param name="id">
        /// The string identifier for the entry to delete.
        /// </param>
        /// <returns>No Content</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteEntry(string id)
        {
            await context.entries.Where(x => x.Id == id).ExecuteDeleteAsync();
            return NoContent();
        }
    }
}
