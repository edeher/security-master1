using Identity.Entities;

namespace Identity.Repositories.Abstractions
{
    public interface IPersonRepository : IRepositoryBase<Person>
    {
        Task<Person?> GetByEmailAsync(string email);
    }
}
