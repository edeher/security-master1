namespace Identity.Dto.Responses
{
    public class LoginResponseDto
    {
        public string Token { get; set; }
        public DateTime ExpirationDate { get; set; }
    }
}
