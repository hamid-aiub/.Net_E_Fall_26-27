using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using IntroToWebApi_E.EF;
using IntroToWebApi_E.Model;
using AutoMapper;
using IntroToWebApi_E.DTOs;

namespace IntroToWebApi_E.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public ProfileController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet("{userId}")]
        public IActionResult getProfile(Guid userId )
        {
            var userProfile = _context.Profiles.FirstOrDefault(p => p.UserId == userId);
            if(userProfile == null)
            {
                return NotFound(new { message = "Profile not found for the specified user." });
            }
            var profileDto = _mapper.Map<ProfileDto>(userProfile);
            return Ok(profileDto);
        }

        public IActionResult CreateProfile(UserProfile profileDto)
        {
            var userProfile = _mapper.Map<ProfileDto>(profileDto);
            _context.Profiles.Add(profileDto);
            _context.SaveChanges();
            return Created();
        }  


    }
}
