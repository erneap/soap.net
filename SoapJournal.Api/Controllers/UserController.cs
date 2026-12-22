using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoapJournal.Api.Data;
using SoapJournal.Library.Users;
using MongoDB.Driver;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Serializers;

namespace SoapJournal.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(AppDBContext context) : ControllerBase
    {
        [HttpGet()]
        public async Task<ActionResult<List<User>>> GetAllUsers()
        {
            List<User> answer = new List<User>();
            var list = await context.users.ToListAsync();
            if (list is not null)
            {
                foreach (UserDB usr in list)
                {
                    User user = this.ConvertUserDBToUser(usr);
                    answer.Add(user);
                }
            }
            answer.Sort();
            return Ok(answer);
        }

        private User ConvertUserDBToUser(UserDB usr)
        {
            User user = new User
            {
                Id = usr.Id,
                Email = usr.Email,
                Password = "",
                PasswordExpires = usr.PasswordExpires,
                BadAttempts = usr.BadAttempts,
                Administrator = usr.Administrator
            };

            if (usr.Name is not null)
            {
                var name = JsonSerializer.Deserialize<Name>(usr.Name);
                if (name is not null)
                {
                    user.Name = name;
                }
            }

            if (usr.ResetToken is not null)
            {
                var token = JsonSerializer.Deserialize<ResetToken>(
                    usr.ResetToken);
                if (token is not null)
                {
                    user.ResetToken = token;
                }
            }

            if (usr.SecurityQuestions is not null)
            {
                var questions = JsonSerializer
                    .Deserialize<List<SecurityQuestion>>(
                        usr.SecurityQuestions);
                if (questions is not null)
                {
                    user.SecurityQuestions = questions;
                }
            }

            if (usr.Preferences is not null)
            {
                var preferences = JsonSerializer.Deserialize<Preferences>(
                    usr.Preferences);
                if (preferences is not null)
                {
                    user.Preferences = preferences;
                }
            }
            return user;
        }

        [HttpGet("user/id/{id}")]
        public async Task<ActionResult<User>> GetUserById(string id)
        {
            var usr = await context.users.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (usr is null)
            {
                return NotFound();
            }
            var user = this.ConvertUserDBToUser(usr);
            return Ok(user);
        }

        [HttpGet("user/email/{email}")]
        public async Task<ActionResult<User>> GetUserByEmail(string email)
        {
            var usr = await context.users.Where(
                x => x.Email.ToLower() == email.ToLower())
                .FirstOrDefaultAsync();
            if (usr is null)
            {
                return NotFound();
            }
            var user = this.ConvertUserDBToUser(usr);
            return Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<User>> CreateUser(User usr)
        {
            var tusr = await context.users.Where(
                x => x.Email.ToLower() == usr.Email.ToLower())
                .FirstOrDefaultAsync();
            var user = new User();
            if (tusr is null)
            {
                tusr = new UserDB();
                var id = ObjectId.GenerateNewId().ToString();
                tusr.Id = id;
                tusr.Email = usr.Email;
                user.SetPassword(user.Password);
                tusr.Password = user.Password;
                tusr.PasswordExpires = user.PasswordExpires;
                tusr.Name = JsonSerializer.Serialize(usr.Name);
                tusr.ResetToken = JsonSerializer.Serialize(usr.ResetToken);
                tusr.SecurityQuestions = JsonSerializer.Serialize(usr.SecurityQuestions);
                tusr.Preferences = JsonSerializer.Serialize(usr.Preferences);
                context.users.Add(tusr);
                await context.SaveChangesAsync();
                user = this.ConvertUserDBToUser(tusr);
                return CreatedAtAction(nameof(GetUserById), user);
            } 
            return BadRequest("User already exists");
        }
    }
}
