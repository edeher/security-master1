using Microsoft.EntityFrameworkCore;
using Identity.Entities;
using Identity.Persistence;
using Identity.Repositories.Abstractions;

namespace Identity.Repositories.Implementations
{
    public class PersonRepository : RepositoryBase<Person>, IPersonRepository
    {
        public PersonRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Person?> GetByEmailAsync(string email)
        {
            return await context.Set<Person>().FirstOrDefaultAsync(x => x.Email == email);
        }
    }
}
