using APIClassWork.Models;
using Microsoft.AspNetCore.Authentication.OAuth.Claims;
using Microsoft.AspNetCore.Mvc;

namespace APIClassWork.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        [BindProperty]
        public static List<UserModel> Users { get; set; } = new List<UserModel>();
        [HttpPost ("Create")]
        public IActionResult Create([FromBody]CreateUserRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var id = Guid.NewGuid();
            Users.Add(new UserModel() { 
                FirstName = request.FirstName,
                LastName = request.LastName,
                Age = request.Age,
                Id = id,
                Created = DateTime.Now
            });
            return CreatedAtAction(
                nameof(GetByID),
                new { id},
                new
                {
                    Id = id,
                    request.FirstName,
                    request.LastName,
                    request.Age
                }
                );
        }
        [HttpGet("{id}")]
        public IActionResult GetByID(Guid id)
        {
            return Ok(new { Id = id });
        }
        [HttpGet ("GetAll")]
        public IActionResult GetAll()
        {
            return CreatedAtAction("getAll",new {Users});
        }
        [HttpPost("Change")]
        public IActionResult ChangeInfo(Guid id, string? firstname, string? lastname, int? age)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            if (Users.FirstOrDefault(u => u.Id == id) == null)
            {
                return BadRequest();
            }
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (firstname != null)
            {
                user.FirstName = firstname.ToString();
            }
            if (lastname != null)
            {
                user.LastName = lastname.ToString();
            }
            if (age != null)
            {
                user.Age = age.Value;
            }
            Users.Remove(Users.FirstOrDefault(u => u.Id == id));
            Users.Add(user);
            return Ok(new {user});
        }
        [HttpPost ("Delete")]
        public IActionResult DeleteById(Guid id)
        {
            Users.Remove(Users.FirstOrDefault(u=>u.Id == id));
            return CreatedAtAction("delete",new {Users});
        }
    }
}
