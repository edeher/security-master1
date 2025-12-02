namespace Identity.Entities
{
    public class Person : EntityBase
    {
        public string Email { get; set; } = default!;
        public string FullName { get; set; } = default!;
    }
}
