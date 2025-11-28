using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace lab16.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TipoController : ControllerBase
    {
        // Servicio 2: Endpoint protegido con rol CORRECTO
        [Authorize(Roles = "Administrator")]
        [HttpGet("Get2RolCorrecto")]
        public IEnumerable<PersonResponse> Get2RolCorrecto()
        {
            return GenerarPersonas();
        }

        // Servicio 3: Endpoint protegido con rol INCORRECTO
        [Authorize(Roles = "UsuarioIncorrecto")]
        [HttpGet("Get2RolIncorrecto")]
        public IEnumerable<PersonResponse> Get2RolIncorrecto()
        {
            return GenerarPersonas();
        }

        private IEnumerable<PersonResponse> GenerarPersonas()
        {
            List<PersonResponse> personas = new List<PersonResponse>();
            for (int i = 1; i <= 100; i++)
            {
                personas.Add(new PersonResponse
                {
                    FirstName = "Persona" + i,
                    LastName = "Apellido" + i
                });
            }
            return personas;
        }
    }

    public class PersonResponse
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
