using Identity.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Api.Controllers
{
    [ApiController]
    [Route("api/persons")]
    public class PersonsController : ControllerBase
    {
        private readonly IPersonService service;

        public PersonsController(IPersonService service)
        {
            this.service = service;
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var response = await service.GetPersonById(id);
            return response.Success ? Ok(response) : NotFound(response);
        }

    }
}
