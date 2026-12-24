using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoapJournal.Api.Data;
using SoapJournal.Library.Users;
using MongoDB.Driver;
using MongoDB.Bson;
using SoapJournal.Library.Exceptions;
using SoapJournal.Library.Web;
using MongoDB.Bson.Serialization.Serializers;

namespace SoapJournal.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(AppDBContext context) : ControllerBase
    {

        /// <summary>
        /// This method is used to retrieve the list of all users registered
        /// in the application storage.  It pulls all the user records and
        /// then converts them to user objects and the list of users is
        /// returned to the calling application.
        /// </summary>
        /// <returns>A list of all current users.</returns>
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

        /// <summary>
        /// This private function is used to convert a user record (UserDB Class) 
        /// to a user object (User class).  Several of the UserDB class 
        /// properties are really other object associated with the user and
        /// stored in the database as a json string.  This routine will convert
        /// these json strings into their proper class objects.
        /// </summary>
        /// <param name="usr"></param>
        /// <returns></returns>
        private User ConvertUserDBToUser(UserDB usr)
        {
            // create the initial user object from the base data.
            User user = new User
            {
                Id = usr.Id,
                Email = usr.Email,
                Password = usr.Password,
                PasswordExpires = usr.PasswordExpires,
                BadAttempts = usr.BadAttempts,
                Administrator = usr.Administrator
            };

            // Convert the name json string to a name object
            if (usr.Name is not null)
            {
                var name = JsonSerializer.Deserialize<Name>(usr.Name);
                if (name is not null)
                {
                    user.Name = name;
                }
            }

            // convert the reset token json string to a ResetToken object.
            if (usr.ResetToken is not null)
            {
                var token = JsonSerializer.Deserialize<ResetToken>(
                    usr.ResetToken);
                if (token is not null)
                {
                    user.ResetToken = token;
                }
            }

            // convert a security questions json string into a list of 
            // security questions objects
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

            // convert the preferences json string into a preferences
            // object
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

        /// <summary>
        /// This private function is used to convert a user object into the
        /// UserDB type object necessary to save in the database.  It is 
        /// necessary to convert the name, reset token, list of security
        /// questions and preferences to json strings.
        /// </summary>
        /// <param name="user">The user object needing to be converted</param>
        /// <returns>A UserDB object that can be saved in the database.</returns>
        private UserDB ConvertUserToUserDB(User user)
        {
            UserDB nUser = new UserDB
            {
                Id = user.Id,
                Email = user.Email,
                Password = user.Password,
                PasswordExpires = user.PasswordExpires,
                BadAttempts = user.BadAttempts,
                Administrator = user.Administrator,
                Name = JsonSerializer.Serialize(user.Name),
                ResetToken = JsonSerializer.Serialize(user.ResetToken),
                SecurityQuestions = JsonSerializer.Serialize(user.SecurityQuestions),
                Preferences = JsonSerializer.Serialize(user.Preferences)
            };
            return nUser;
        }

        /// <summary>
        /// This method will provide a single user pulled from the database
        /// by either its identifier or its email address.  Because the 
        /// database holds UserDB records, we will use the conversion 
        /// routine above to convert the record into a user object.
        /// </summary>
        /// <param name="id">
        /// Either the user's identifier or email address string.
        /// </param>
        /// <returns>
        /// The user object that corresponds to the identifier or email address.
        /// </returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(string id)
        {
            var usr = await context.users.Where(
                x => (x.Id == id) || (x.Email.ToLower() == id.ToLower()))
                .FirstOrDefaultAsync();
            if (usr is null)
            {
                return NotFound();
            }
            var user = this.ConvertUserDBToUser(usr);
            return Ok(user);
        }

        /// <summary>
        /// This method is used for authenticating a user based on their email
        /// address and password combination
        /// </summary>
        /// <param name="login"></param>
        /// <returns></returns>
        [HttpPost("authenticate")]
        public async Task<ActionResult<string>> Authenticate(LoginRequest login)
        {
            var tusr = await context.users.Where(
                x => x.Email.Equals(login.Email))
                .FirstOrDefaultAsync();
            if (tusr is not null)
            {
                User user = this.ConvertUserDBToUser(tusr);
                try
                {
                    var valid = user.Authenticate(login.Password);
                    if (valid)
                    {
                        tusr.BadAttempts = user.BadAttempts;
                        await context.SaveChangesAsync();
                        return Ok(user);
                    }
                } catch (PasswordException pe)
                {
                    tusr.BadAttempts = user.BadAttempts;
                    await context.SaveChangesAsync();
                    return BadRequest(pe.Message);
                } catch (Exception e)
                {
                    return BadRequest(e.StackTrace);
                }
            }
            return NotFound("User not found");
        }

        [HttpPost]
        public async Task<ActionResult<User>> CreateUser([FromBody] User usr)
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
                user.SetPassword(usr.Password);
                tusr.Password = user.Password;
                tusr.PasswordExpires = user.PasswordExpires;
                tusr.Name = JsonSerializer.Serialize(usr.Name);
                tusr.ResetToken = JsonSerializer.Serialize(usr.ResetToken);
                tusr.SecurityQuestions = JsonSerializer.Serialize(usr.SecurityQuestions);
                tusr.Preferences = JsonSerializer.Serialize(usr.Preferences);
                context.users.Add(tusr);
                await context.SaveChangesAsync();
                user = this.ConvertUserDBToUser(tusr);
                return CreatedAtAction(nameof(GetUser), new { id = user.Email }, user);
            } 
            return BadRequest("User already exists");
        }

        [HttpPut]
        public async Task<ActionResult<User>> UpdateUser(
            [FromBody] UpdateUserRequest update)
        {
            var tusr = await context.users.Where(x => x.Id == update.Id)
                .FirstOrDefaultAsync();
            if (tusr is not null)
            {
                var user = this.ConvertUserDBToUser(tusr);
                if (user is not null)
                {
                    try
                    {
                        user.UpdateUser(update.Field, update.Value);
                        UserDB duser = this.ConvertUserToUserDB(user);
                        context.Entry(tusr).CurrentValues.SetValues(duser);
                        await context.SaveChangesAsync();

                        return Ok(user);
                    } catch (Exception e)
                    {
                        return BadRequest(e.Message);
                    }
                }
            }
            return NotFound("User not found");
        }
    }
}
