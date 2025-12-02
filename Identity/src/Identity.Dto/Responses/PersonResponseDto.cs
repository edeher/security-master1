namespace Identity.Dto.Responses
{
    public class PersonResponseDto
    {
        public int Id { get; set; }
        public string Email { get; set; } = default!;
        public string FullName { get; set; } = default!;
        public bool Status { get; set; }
    }
}
