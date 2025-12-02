namespace Identity.Entities.Configuration
{
    public class AppSettings
    {
        public Jwt Jwt { get; set; }
    }

    public class Jwt
    {
        public string JWTKey { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public int LifetimeInSeconds { get; set; }
    }
}
