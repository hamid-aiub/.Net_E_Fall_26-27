namespace IntroToWebApi_E.DTOs
{
    public class ProfileDto
    {
        public Guid id { get; set; }

        public string? first_name { get; set; }

        public string? last_name { get; set; }

        public string? address { get; set; }

        public string? phone { get; set; }

        //public Guid UserId { get; set; }
    }
}
