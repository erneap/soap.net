using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoapJournal.Api.Data;
using SoapJournal.Library.Bible;
using SoapJournal.Library.Web;

namespace SoapJournal.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InitialController(AppDBContext context) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<InitialResponse>> GetInitial()
        {
            InitialResponse answer = new InitialResponse();

            List<BookDB> books = await context.books.ToListAsync<BookDB>();
            foreach (BookDB item in books)
            {
                answer.Books.Add(new Book
                {
                    Id = item.Id,
                    Abbrev = item.Abbrev,
                    Title = item.Title,
                    Chapters = item.Chapters,
                    Testament = item.Testament,
                    Apocryphal = item.Apocryphal
                });
            }
            answer.Books.Sort();

            List<Translation> translations = await context.translations.ToListAsync<Translation>();
            foreach (Translation item in translations)
            {
                answer.Translations.Add(item);
            }
            answer.Translations.Sort();
            
            List<PlanDB> plans = await context.plans.ToListAsync<PlanDB>();
            foreach (PlanDB item in plans)
            {
                Plan plan = new Plan
                {
                    Id = item.Id,
                    Name = item.Name,
                    Type = item.Type
                };
                answer.Plans.Add(plan);
            }
            answer.Plans.Sort();

            return Ok(answer);
        }
    }
}
