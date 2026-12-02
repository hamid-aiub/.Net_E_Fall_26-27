using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IntroToWebApi_E.Model
{
    [Table("profiles")]
    public class UserProfile
    {
        [Key]
        public Guid id { get; set; }

        public string? first_name { get; set; }

        public string? last_name { get; set; }

        public string? address { get; set; }

        public string? phone { get; set; }

        public Guid UserId { get; set; }

        public User? User { get; set; }

    }
}
