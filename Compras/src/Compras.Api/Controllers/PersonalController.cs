using Compras.Service;
using Microsoft.AspNetCore.Mvc;

namespace Compras.Api.Controllers
{
    [ApiController]
    [Route("api/personal")]
    public class PersonalController : ControllerBase
    {
        private readonly IPersonService service;

        public PersonalController(IPersonService service)
        {
            this.service = service;
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var response = await service.GetPersonaAsync(id);
            return response.Success ? Ok(response) : NotFound(response);
        }
    }
}
