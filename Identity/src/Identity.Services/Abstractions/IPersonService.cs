using Identity.Dto.Responses;

namespace Identity.Services.Abstractions;

public interface IPersonService
{
    Task<BaseResponseGeneric<PersonResponseDto>> GetPersonById(int Id);
}