// Controllers/UsersController.cs
using FirstWebApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private static List<User> users = new List<User>
        {
            new User { Id = 1, Name = "Waqas" },
            new User { Id = 2, Name = "Aamir" },
            new User { Id = 3, Name = "Sheraz" }
        };

        //Get all users.
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(users);
        }

        //Get user with id.
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);

            if (user == null)
                return NotFound("User with given ID was not found");

            return Ok(user);
        }

        //Create user.
        [HttpPost]
        public IActionResult Create([FromBody] User user)
        {
            // Check if user with same Id already exists
            var existingUser = users.FirstOrDefault(u => u.Id == user.Id);
            if (existingUser != null)
                return BadRequest("User with this Id already exists");

            users.Add(user);
            return Created($"/api/users/{user.Id}", new { message = "User created successfully", newUser = user });
        }

        //Update user - PUT.
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateUserDto updateUser)
        {
            // no manual validation needed anymore!

            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound("User with given ID was not found");

            user.Name = updateUser.Name;
            return Ok(new { message = "User updated successfully", user = user });
        }

        //Delete user.
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound("User with given ID was not found");

            users.Remove(user);
            return Ok(new { message = "User deleted successfully", user = user });
        }
    }
}