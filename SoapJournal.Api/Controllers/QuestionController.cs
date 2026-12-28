using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoapJournal.Api.Data;
using SoapJournal.Library.Users;
using SoapJournal.Library.Web;

namespace SoapJournal.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class QuestionController(AppDBContext context) : ControllerBase
    {
        /// <summary>
        /// This method will pull all the security questions from the databse.
        /// </summary>
        /// <returns>
        /// A list of security questions.
        /// </returns>
        [HttpGet]
        public async Task<ActionResult<List<Question>>> GetAllQuestions()
        {
            var questions = await context.questions.ToListAsync();
            if (questions is not null)
            {
                questions.Sort();
                return Ok(questions);
            }
            return NotFound("No questions found");
        }

        /// <summary>
        /// This method will pull a single security question from the database
        /// based on the question identifier.
        /// </summary>
        /// <param name="id">
        /// The integer value for the identifier
        /// </param>
        /// <returns>
        /// The security question for this identifier.
        /// </returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Question>> GetQuestion(int id)
        {
            var question = await context.questions.Where(x => x.Id == id)
                .FirstOrDefaultAsync();
            if (question is not null)
            {
                return Ok(question);
            }
            return NotFound("Question not found");
        }

        /// <summary>
        /// This method will create a new security question text, but it 
        /// checks the database for others with this same text.  If already
        /// in the database it will send a bad request notice.
        /// </summary>
        /// <param name="req">
        /// An UpdateRequest object to provide the question text.
        /// </param>
        /// <returns>
        /// The new security question.
        /// </returns>
        [HttpPost]
        public async Task<ActionResult<Question>> AddQuestion(
            [FromBody]UpdateRequest req)
        {
            // first check to see if it already exists in the database
            var equestion = await context.questions.Where(x => 
                x.question.ToLower() == req.Value.ToLower())
                .FirstOrDefaultAsync();
            if (equestion is null)
            {
                Question quest = new Question
                {
                    question = req.Value
                };
                var result = await context.questions.AddAsync(quest);
                int rowsAffected = await context.SaveChangesAsync();
                quest.Id = result.Entity.Id;
                return Ok(quest);
            }
            return BadRequest("Question already exists");
        }

        /// <summary>
        /// This method will update the text for a question based on the
        /// question's identifier
        /// </summary>
        /// <param name="req">
        /// An UpdateRequest object using only the identifier and a value.
        /// </param>
        /// <returns>
        /// The corrected security question.
        /// </returns>
        [HttpPut]
        public async Task<ActionResult<Question>> UpdateQuestion(
            [FromBody]UpdateRequest req)
        {
            int questID = Convert.ToInt32(req.Id);
            var question = await context.questions.Where(x => x.Id == questID)
                .FirstOrDefaultAsync();
            if (question is not null)
            {
                question.question = req.Value;
                await context.SaveChangesAsync();
                return Ok(question);
            }
            return NotFound("Question not found");
        }

        /// <summary>
        /// This method will remove one security question from the database
        /// </summary>
        /// <param name="id">
        /// The integer value for the questions identifier.
        /// </param>
        /// <returns>
        /// No Content result
        /// </returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteQuestion(int id)
        {
            await context.questions.Where(x => x.Id == id).ExecuteDeleteAsync();

            return NoContent();
        }
    }
}
