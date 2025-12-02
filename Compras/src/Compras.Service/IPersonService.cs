using Compras.Dto;
using Compras.Entities;

namespace Compras.Service;

public interface IPersonService
{
    Task<BaseResponseGeneric<Person>> GetPersonaAsync(int id);
}