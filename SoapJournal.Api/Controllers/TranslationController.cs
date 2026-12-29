using Microsoft.AspNetCore.Authorization;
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
    [Authorize(Roles = "Admin")]
    public class TranslationController(AppDBContext context) : ControllerBase
    {
        /// <summary>
        /// This method is used to retrieve the entire list of translations
        /// from the database.
        /// </summary>
        /// <returns>
        /// A list of translations.
        /// </returns>
        [HttpGet]
        public async Task<ActionResult<List<Translation>>> GetTranslations()
        {
            var translations = await context.translations.ToListAsync();
            if (translations is not null)
            {
                translations.Sort();
                return Ok(translations);
            }
            return NotFound("No translations found");
        }

        /// <summary>
        /// This method will provide a single translation based on its integer
        /// identifier
        /// </summary>
        /// <param name="id">
        /// An integer value for the identifier for the translation
        /// </param>
        /// <returns>
        /// A translation object associated with the identifier.
        /// </returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Translation>> GetTranslation(int id)
        {
            var translation = await context.translations.Where(x => x.Id == id)
                .FirstOrDefaultAsync();
            if (translation is not null)
            {
                return Ok(translation);
            }
            return NotFound("Translation not found");
        }

        /// <summary>
        /// This method will create a new translation, but checks to ensure
        /// that the abbreviation and title are not used in any other 
        /// translation in the database.
        /// </summary>
        /// <param name="req">
        /// A NewTranlationRequest object with the new abbreviation and 
        /// title included.
        /// </param>
        /// <returns>
        /// A translation object with the new data.
        /// </returns>
        [HttpPost]
        public async Task<ActionResult<Translation>> CreateTranslation(
            NewTranslationRequest req)
        {
            var trans = await context.translations
                .Where(x => x.Abbreviation.ToLower() == req.Abbreviation.ToLower()
                || x.Title.ToLower() == req.Title.ToLower())
                .FirstOrDefaultAsync();
            if (trans is null)
            {
                int last = -1;
                var translist = await context.translations.ToListAsync();
                foreach (Translation t in translist)
                {
                    if (t.Id > last) last = t.Id;
                }
                var ntrans = new Translation
                {
                    Id = last + 1,
                    Abbreviation = req.Abbreviation,
                    Title = req.Title
                };
                var result = await context.translations.AddAsync(ntrans);
                await context.SaveChangesAsync();
                ntrans.Id = result.Entity.Id;
                return Ok(ntrans);
            }
            return BadRequest("Translation already present");
        }

        /// <summary>
        /// This method is used to update the translation based on identifier,
        /// field and value.
        /// </summary>
        /// <param name="req">
        /// An UpdateRequest object with the identifier, field and value.
        /// </param>
        /// <returns>
        /// The updated translation.
        /// </returns>
        [HttpPut]
        public async Task<ActionResult<Translation>> UpdateTranslation(
            UpdateRequest req)
        {
            var tid = Convert.ToInt32(req.Id);
            var trans = await context.translations.Where(x => x.Id == tid)
                .FirstOrDefaultAsync();
            if (trans is not null)
            {
                trans.Update(req.Field, req.Value);
                await context.SaveChangesAsync();
                return Ok(trans);
            }
            return NotFound("Translation not found");
        }

        /// <summary>
        /// This method is used to delete a single translation from the
        /// database.
        /// </summary>
        /// <param name="id">
        /// An integer value as a string for the identifier of the
        /// translation to delete
        /// </param>
        /// <returns>
        /// No content
        /// </returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTranslation(string id)
        {
            var tid = Convert.ToInt32(id);
            await context.translations.Where(x => x.Id == tid)
                .ExecuteDeleteAsync();
            return NoContent();
        }
    }
}
