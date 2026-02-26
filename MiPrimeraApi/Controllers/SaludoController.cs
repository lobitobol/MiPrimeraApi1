using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MiPrimeraApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SaludoController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { mensaje = "Hola desde mi API 🚀" });
        }

        [HttpGet("{nombre}")]
        public IActionResult GetNombre(string nombre)
        {
            return Ok(new { mensaje = $"Hola {nombre}" });
        }
    }
}
