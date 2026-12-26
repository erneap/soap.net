using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoapJournal.Api.Data;
using SoapJournal.Library.Bible;

namespace SoapJournal.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PlanController(AppDBContext context) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<ActionResult<Plan>> GetPlan(string id)
        {
            var dplan = await context.plans.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (dplan is not null)
            {
                Plan plan = new Plan
                {
                    Id = dplan.Id,
                    Name = dplan.Name,
                    Type = dplan.Type
                };
                var months = JsonSerializer.Deserialize<List<PlanMonth>>(dplan.Months);
                if (months is not null)
                {
                    plan.Months = months;
                }
                return Ok(plan);
            }
            return NotFound("Plan not found");
        }
    }
}
