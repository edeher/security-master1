using Compras.Entities;
using System.Text.Json;
using Compras.Dto;

namespace Compras.Service
{
    public class PersonService : IPersonService
    {
        private readonly HttpClient httpClient;

        public PersonService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<BaseResponseGeneric<Person>> GetPersonaAsync(int id)
        {
            //var response = await httpClient.GetAsync($"https://localhost:7225/api/persons/{id}");
            //response.EnsureSuccessStatusCode();
            //var persona = await response.Content.ReadAsAsync<Person>();
            //return persona;

            var response = await httpClient.GetAsync($"https://localhost:7225/api/persons/{id}");
            response.EnsureSuccessStatusCode();

            var jsonString = await response.Content.ReadAsStringAsync();
            var persona = JsonSerializer.Deserialize<BaseResponseGeneric<Person>>(jsonString, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true // Ignorar mayúsculas y minúsculas en los nombres de las propiedades
            });

            return persona!;
        }
    }
}
