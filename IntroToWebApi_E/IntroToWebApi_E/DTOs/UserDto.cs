using System.ComponentModel.DataAnnotations;

namespace IntroToWebApi_E.DTOs
{
    public class UserDto
    {
        public Guid id { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string email { get; set; }

        public string? department { get; set; }

        public int? CreditCompleted { get; set; }

        public ProfileDto profile { get; set; }

    }
}
