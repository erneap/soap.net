using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoapJournal.Api.Data;
using SoapJournal.Library.Entries;

namespace SoapJournal.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EntriesController(AppDBContext context) : ControllerBase
    {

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
    }
}
