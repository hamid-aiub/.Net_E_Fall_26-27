using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using IntroToWebApi_E.EF;
using IntroToWebApi_E.Model;
using IntroToWebApi_E.Guard;
using IntroToWebApi_E.DTOs;
using AutoMapper;
using IntroToWebApi_E.Mapper;
using Microsoft.EntityFrameworkCore;

namespace IntroToWebApi_E.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public UserController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet("")]
        //[SessionAuthorizer]
        public IActionResult GetUsers()
        {
            var users = _context.Users.ToList();
            var userDtos = new List<UserDto>();
            foreach(var user in users)
            {
                var userDto = new UserDto
                {
                    id = user.id,
                    email = user.email,
                    department = user.department,
                    CreditCompleted = user.CreditCompleted,
                    
                };
                userDtos.Add(userDto);
            }
            return StatusCode(200, userDtos);
        }

        [HttpGet("{department}")]
        public IActionResult GetUsersByDepartment(string department)
        {
            var users = _context.Users.Include(p=>p.Profile).Where(u => u.department == department).ToList();
            var userDtos =_mapper.Map<List<UserDto>>(users);
            return Ok(userDtos);
           
        }

        [HttpPost("")]
        public IActionResult CreateUser(User user)
        {
            var exisitngUser = _context.Users.FirstOrDefault(u => u.email == user.email);
            if(user != null)
            {
                return StatusCode(409, new {message = "User with this email already exists",});
            }
            _context.Users.Add(user);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetUsers), new { id = user.id }, user);
        }

        [HttpPatch("{id}")]
        public IActionResult UpdateUser(Guid id, UpdateUserDto updatedUser)
        {
            var user = _context.Users.FirstOrDefault(s => s.id == id);
            if (user == null)
            {
                return NotFound();
            }
            else
            {
                user.email = updatedUser.email;
                user.password = updatedUser.password;
                user.department = updatedUser.department;
                user.CreditCompleted = updatedUser.CreditCompleted;
                _context.SaveChanges();
                return StatusCode(200, new { message = "User updated successfully" });
            }

        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser(Guid id)
        {
            var user = _context.Users.FirstOrDefault(s=>s.id == id);
            if (user == null)
            {
                return NotFound();
            }

            _context.Users.Remove(user);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto credentials)
        { 
            var user = _context.Users.FirstOrDefault(u => u.email == credentials.email && u.password == credentials.password);
            if (user == null)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }
            HttpContext.Session.SetString("email", user.email);
            return Ok(new { message = "Login successful", user = user });
        }
    }
}
