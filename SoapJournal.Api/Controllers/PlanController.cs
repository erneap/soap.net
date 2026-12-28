using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using SoapJournal.Api.Data;
using SoapJournal.Library.Bible;
using SoapJournal.Library.Web;

namespace SoapJournal.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PlanController(AppDBContext context) : ControllerBase
    {
        /// <summary>
        /// This method will provide the complete list of bible reading plans
        /// from the database.
        /// </summary>
        /// <returns>
        /// A list of available reading plans.
        /// </returns>
        [HttpGet]
        public async Task<ActionResult<List<PlanDB>>> GetPlans()
        {
            List<Plan> plans = new List<Plan>();
            var dplans = await context.plans.ToListAsync();
            foreach (PlanDB dplan in dplans)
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
                plans.Add(plan);
            }
            return Ok(plans);
        }

        /// <summary>
        /// This method will provide the complete reading plan for the given 
        /// plan identifier.
        /// </summary>
        /// <param name="id">
        /// A string value for the plan identifier.
        /// </param>
        /// <returns>
        /// A reading plan object with all the data from the database.
        /// </returns>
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

        /// <summary>
        /// This method will be used to create a new reading plan, but it will 
        /// check to see if a plan with this name.
        /// </summary>
        /// <param name="req">
        /// A CreatePlanRequest object with the name, type of plan (bydate or 
        /// circular), and an optional number of days for circular plan type.
        /// </param>
        /// <returns>
        /// The new reading plan.
        /// </returns>
        [HttpPost]
        public async Task<ActionResult<Plan>> CreatePlan(CreatePlanRequest req)
        {
            var dplan = await context.plans
                .Where(x => x.Name.ToLower() == req.Name.ToLower())
                .FirstOrDefaultAsync();
            if (dplan is null)
            {
                Plan plan = new Plan
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Name = req.Name,
                    Type = req.Type
                };
                plan.CreateMonths(req.Days);
                PlanDB dp = new PlanDB
                {
                    Id = plan.Id,
                    Name = plan.Name,
                    Type = plan.Type,
                    Months = JsonSerializer.Serialize(plan.Months)
                };
                await context.plans.AddAsync(dp);
                await context.SaveChangesAsync();
                return Ok(plan);
            }
            return BadRequest("Plan already present");
        }

        /// <summary>
        /// This method is used to update a plan by its identifier.  It will 
        /// update the plan, its months, days and readings.
        /// </summary>
        /// <param name="req">
        /// A UpdatePlanRequest object to describe the action and the value
        /// to update it with.
        /// </param>
        /// <returns>
        /// A plan object for the identifier as updated.
        /// </returns>
        [HttpPut]
        public async Task<ActionResult<Plan>> UpdatePlan(UpdatePlanRequest req)
        {
            var dplan = await context.plans.Where(x => x.Id == req.Id)
                .FirstOrDefaultAsync();
            if (dplan is not null)
            {
                var months = JsonSerializer.Deserialize<List<PlanMonth>>(
                    dplan.Months);
                Plan plan = new Plan
                {
                    Id = dplan.Id,
                    Name = dplan.Name,
                    Type = dplan.Type
                };
                if (months is not null)
                {
                    plan.Months = months;
                } else
                {
                    plan.CreateMonths(365);
                }
                plan.Update(req.Field, req.Value, req.Month, req.Day, req.ReadingID);
                PlanDB dp = new PlanDB
                {
                    Id = plan.Id,
                    Name = plan.Name,
                    Type = plan.Type,
                    Months = JsonSerializer.Serialize(plan.Months)
                };
                context.Entry(dplan).CurrentValues.SetValues(dp);
                await context.SaveChangesAsync();
                return Ok(plan);
            }
            return NotFound("Reading plan not found");
        }

        /// <summary>
        /// This method will delete a reading plan from the database
        /// </summary>
        /// <param name="id">
        /// A string value for the plan identifier to delete.
        /// </param>
        /// <returns>
        /// No Content
        /// </returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePlan(string id)
        {
            await context.plans.Where(x => x.Id == id).ExecuteDeleteAsync();
            return NoContent();
        }
    }
}
