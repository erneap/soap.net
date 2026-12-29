using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoapJournal.Api.Data;
using SoapJournal.Library.Users;
using MongoDB.Driver;
using MongoDB.Bson;
using SoapJournal.Library.Exceptions;
using SoapJournal.Library.Web;
using SoapJournal.Library.Entries;
using System.Text;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using SoapJournal.Api.Services;

namespace SoapJournal.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController(AppDBContext context, IEmailService email) : ControllerBase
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
        /// <param name="login">
        /// A LoginRequest class with the proposed user's email address and 
        /// password.
        /// </param>
        /// <returns>
        /// If a good authentication, this method returns a login response with 
        /// the user's object and the JsonWebToken for data authentication.  if
        /// the authentication is bad, then method will return the reason for 
        /// the bad authentication or NotFound.
        /// </returns>
        [HttpPost("authenticate")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponse>> Authenticate(LoginRequest login)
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
                        // A good authentication, so create save teh user's bad attempts
                        // information to the database.
                        tusr.BadAttempts = user.BadAttempts;
                        await context.SaveChangesAsync();

                        // Create the response object and add the user data.
                        var response = new LoginResponse();
                        response.User = user;

                        // pull an initial 90-days entries from the database to be
                        // included with the response and add the list to the
                        // response.
                        DateTime days90 = DateTime.Now.AddDays(-90);
                        var list = await context.entries.Where(
                            x => x.EntryDate > days90 && x.UserId == user.Id)
                            .ToListAsync();
                        response.Entries = new List<Entry>();
                        if (list is not null)
                        {
                            foreach (EntryDB item in list)
                            {
                                if (item.Entry is not null)
                                {
                                    var entry = JsonSerializer.Deserialize<Entry>(item.Entry);
                                    if (entry is not null)
                                    {
                                        response.Entries.Add(entry);
                                    }
                                }
                            }
                            response.Entries.Sort();
                        }

                        // get the JsonWebToken string and add to the response.  
                        // it is possible that an exception will be given here
                        // so pass this instead if given.
                        try
                        {
                            var jwtGenerator = new JwtTokenGenerator();
                            var token = jwtGenerator.CreateToken(user.Id, user.Email,
                                (user.Administrator) ? "Admin" : "User");
                            if (token is not null)
                            {
                                response.Token = token;
                            } else
                            {
                                response.Token = "";
                            }
                        } catch (TokenException te)
                        {
                            return BadRequest(te.Message);
                        }
                        return Ok(response);
                    }
                } catch (PasswordException pe)
                {
                    tusr.BadAttempts = user.BadAttempts;
                    await context.SaveChangesAsync();
                    return Unauthorized(pe.Message);
                } catch (Exception e)
                {
                    return BadRequest(e.StackTrace);
                }
            }
            return NotFound("User not found");
        }

        /// <summary>
        /// This method is used to create a new user in the database from data
        /// passed as a user object.  This must include an email address, 
        /// plain text password, name information.
        /// </summary>
        /// <param name="usr">
        /// A user object is passed to this method as the body of the post
        /// request which includes the user's email address, a plain text
        /// password, and a minimum of first and last name.
        /// </param>
        /// <returns>
        /// A resultant user record will be returned, or a bad request with
        /// a message as to the reason for the bad request.
        /// </returns>
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<User>> CreateUser([FromBody] User usr)
        {
            var message = new StringBuilder();
            if (usr.Email == "")
            {
                message.Append("Email not provided");
            }
            if (usr.Password == "")
            {
                if (message.ToString() != "")
                {
                    message.Append(", ");
                }
                message.Append("Password not provided");
            }
            if (usr.Name.First == "")
            {
                if (message.ToString() != "")
                {
                    message.Append(", ");
                }
                message.Append("First Name not provided");
            }
            if (usr.Name.Last == "")
            {
                if (message.ToString() != "")
                {
                    message.Append(", ");
                }
                message.Append("Last Name not provided");
            }
            if (message.ToString() != "")
            {
                return BadRequest(message.ToString());
            }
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

        /// <summary>
        /// This method will provide a token string as the first part of a
        /// user password reset via a reset token passed as an email to the 
        /// user.
        /// </summary>
        /// <param name="update">
        /// An UpdateRequest object that contains the user's email address.
        /// </param>
        /// <returns>
        /// a string token value or a badrequest or not found response.
        /// </returns>
        [HttpPost("forgot/reset")]
        [AllowAnonymous]
        public async Task<ActionResult<string>> StartReset(
            [FromBody]UpdateRequest update)
        {
            var usr = await context.users.Where(x => x.Email == update.Id)
                .FirstOrDefaultAsync();
            if (usr is not null)
            {
                var user = this.ConvertUserDBToUser(usr);
                if (user is not null)
                {
                    var token = user.ResetToken.SetToken();
                    string message = "<!DOCTYPE html>\n<html>\n<head>\n<style>\n"
                        + "body { background-color:lightblue;display:flex;"
                        + "flex-direction:column;justify-content:center;"
                        + "align-items:center;padding:10px;}\n"
                        + "div.main {display:flex;flex-direction:column;"
                        + "justify-content:center;align-items: center;}\n"
                        + "div.password {background-color:blue;color:white;"
                        + "display:flex;flex-direction:column;justify-content:"
                        + "center;align-items:center;padding: 10px;}\n</style>"
                        + "\n</head>\n<body>\n<h1>Soap Journal Web Application"
                        + "</h1>\n<h2>Forgot Your Password</h2>\n<div "
                        + "class=\"main\">\n<p>\nYou have notified the site "
                        + "that you've forgotten your password.  The process "
                        + "for re-establishing log in privileges is in effect.  "
                        + "Please copy the token string below and click the link "
                        + "to get you back to a web page to change your "
                        + "forgotten password.\n</p>\n<p>We are glad that you've "
                        + "choosen to enrich your life through faith!</p>\n"
                        + "<div class=\"password\">\n"
                        + "<p>The following is your token string to verify "
                        + "you are the account holder:</p>\n<h2 style=\"color: "
                        + "yellow;\">" + token + "</h2>\n<p style=\"color:"
                        + "lightpink;text-decoration: underline;\">\n"
                        + "<a href=\"http://www.soapjournal.org/forgot\">Link "
                        + "back to site</a>\n</p>\n</div>\n<div style=\""
                        + "margin-top: 25px;\">Thanks again, the webmaster."
                        + "</div>\n</div>\n</body>\n</html>";
                    await email.SendEmailAsync(user.Email, "Password Reset", 
                        message);
                    return Ok(token);
                } else
                {
                    return NotFound("Couldn't convert user");
                }
            } 
            return NotFound("User not found");
        }

        /// <summary>
        /// This method is the second part for a token-based password reset.
        /// The UpdateRequest object data includes the user's email address
        /// the sent token via an email, and the new password.
        /// </summary>
        /// <param name="reset">
        /// An UpdateRequest object that contains the required information.
        /// </param>
        /// <returns>
        /// A boolean value (true) for a good password change, or BadRequest
        /// or NotFound responses.
        /// </returns>
        [HttpPut("forgot/reset")]
        [AllowAnonymous]
        public async Task<ActionResult<bool>> CompleteReset(
            [FromBody] UpdateRequest reset)
        {
            var usr = await context.users.Where(x => x.Email == reset.Id)
                .FirstOrDefaultAsync();
            if (usr is not null)
            {
                var user = this.ConvertUserDBToUser(usr);
                var valid = user.ResetToken.CheckToken(reset.Field);
                if (valid)
                {
                    try {
                        user.SetPassword(reset.Value);
                        usr = this.ConvertUserToUserDB(user);
                        await context.SaveChangesAsync();
                        return true;
                    } catch (PasswordException pe)
                    {
                        return BadRequest(pe.Message);
                    }
                }
                return BadRequest("Token invalid");
            } 
            return NotFound("User not found");
        }

        /// <summary>
        /// This method is used to start the forgot password, change by 
        /// security question.  The user will pass their email address to this
        /// controller and the server will determine a random number 0-2 to 
        /// pull the user's question.  It will pass back the user's identifier
        /// plus the chosen question id and text.  This will allow the 
        /// client application to display the question text and pass the user
        /// identifier, question id and answer back, along with the new 
        /// password 
        /// </summary>
        /// <param name="request">
        /// An UpdateRequest object that contains the user's email address
        /// </param>
        /// <returns>
        /// A QuestionReponse object with the user's identifier, the 
        /// randomly selected question identifier and text.
        /// </returns>
        [HttpPost("forgot/question")]
        public async Task<ActionResult<QuestionResponse>> GetSecurityQuestion(
            [FromBody] UpdateRequest request)
        {
            var usr = await context.users.Where(x => x.Email == request.Id)
                .FirstOrDefaultAsync();
            var questions = await context.questions.ToListAsync();
            if (usr is not null)
            {
                User user = this.ConvertUserDBToUser(usr);
                int questId = RandomNumberGenerator.GetInt32(3);
                string question = "";
                foreach (Question q in questions)
                {
                    if (q.Id == questId)
                    {
                        question = q.question;
                    }
                }
                QuestionResponse answer = new QuestionResponse
                {
                    Id = user.Id,
                    QuestionId = user.SecurityQuestions[questId].Id,
                    Question = question
                };
                return Ok(answer);
            }
            return NotFound("User not found");
        }

        /// <summary>
        /// This method will reset the user's password if the returned question 
        /// id and answer are valid.
        /// </summary>
        /// <param name="request">
        /// An UpdateRequest object with the user's identifier, the question
        /// identifier, a possible answer to the security question, and the
        /// new password.  It is possible that the new password will be invalid
        /// so it might return an error.
        /// </param>
        /// <returns>
        /// A boolean true value if complete, or an error code.
        /// </returns>
        [HttpPut("forgot/question")]
        public async Task<ActionResult<bool>> SecurityQuestionReset(
            [FromBody] UpdateRequest request)
        {
            var usr = await context.users.Where(x => x.Id == request.Id).FirstOrDefaultAsync();
            if (usr is not null)
            {
                User user = this.ConvertUserDBToUser(usr);
                bool valid = false;
                foreach (SecurityQuestion quest in user.SecurityQuestions)
                {
                    if (quest.Id == Convert.ToInt32(request.OptionalId))
                    {
                        valid = quest.CheckAnswer(request.Field);
                    }
                }
                if (valid)
                {
                    try
                    {
                        user.SetPassword(request.Value);
                        UserDB duser = this.ConvertUserToUserDB(user);
                        context.Entry(usr).CurrentValues.SetValues(duser);
                        await context.SaveChangesAsync();
                        return true;
                    } catch (PasswordException pe)
                    {
                        return BadRequest(pe.Message);
                    } catch (Exception e)
                    {
                        return BadRequest(e.Message);
                    }
                }
                return BadRequest("Answer not valid");
            }
            return NotFound("User not found");
        }

        /// <summary>
        /// This method will be used to update the user record by field and
        /// value strings.  The update request object provides the user's
        /// identifier and the field and value strings.  You will be able to
        /// update the user's email address, password, unlock the account,
        /// name and preference information.
        /// </summary>
        /// <param name="update">
        /// An UpdateUserRequest object with the userid to update, the
        /// field to update and the value to place in that field.
        /// </param>
        /// <returns>
        /// The user object with the updated information.
        /// </returns>
        [HttpPut]
        public async Task<ActionResult<User>> UpdateUser(
            [FromBody] UpdateRequest update)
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

        [HttpPut("question")]
        public async Task<ActionResult<User>> UpdateUserQuestion(
            UpdateRequest req)
        {
            int qid = Convert.ToInt32(req.OptionalId);
            var usr = await context.users.Where(x => x.Id == req.Id)
                .FirstOrDefaultAsync();
            if (usr is not null)
            {
                User user = this.ConvertUserDBToUser(usr);
                if (user.SecurityQuestions.Count < 3)
                {
                    for (var i = user.SecurityQuestions.Count; i < 3; i++)
                    {
                        user.SecurityQuestions.Add(new SecurityQuestion{Id = i+1});
                    }
                }
                for (var i=0; i < 3; i++)
                {   
                    SecurityQuestion q = user.SecurityQuestions[i];
                    if (q.Id == qid)
                    {
                        if (req.Field.ToLower() == "question")
                        {
                            var questid = Convert.ToInt32(req.Value);
                            var quest = await context.questions.Where(
                                x => x.Id == questid).FirstOrDefaultAsync();
                            if (quest is not null) {
                                q.Question = quest.question;
                            }
                        } else
                        {
                            q.SetAnswer(req.Value);
                        }
                        user.SecurityQuestions[i] = q;
                    }
                }

                UserDB duser = this.ConvertUserToUserDB(user);
                context.Entry(usr).CurrentValues.SetValues(duser);
                await context.SaveChangesAsync();
            }
            return NotFound("User not found");
        }

        /// <summary>
        /// This method will delete a user and any associated entries from
        /// the database
        /// </summary>
        /// <param name="id">
        /// A string value for the user identifier to delete
        /// </param>
        /// <returns>
        /// a no content for completion of the delete.
        /// </returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUser(string id)
        {
            // Delete the user record from the database
            var deleteCount = await context.users
                .Where(x => x.Id == id).ExecuteDeleteAsync();

            if (deleteCount > 0) 
            {
                // delete any associated entries with this user.
                await context.entries.Where(x => x.UserId == id)
                    .ExecuteDeleteAsync();
            }

            return NoContent();
        }
    }
}
