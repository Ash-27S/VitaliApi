using Microsoft.AspNetCore.Mvc;
using VitaliAPI.Services;
using VitaliAPI.Models;
using VitaliAPI.Auth;

namespace VitaliAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacientesController : ControllerBase
    {
        private readonly PacienteService _service;

        public PacientesController(PacienteService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("buscar")]
        public IActionResult Buscar(string cedula)
        {
            var paciente = _service.GetByCedula(cedula);
            if (paciente == null) return NotFound();
            return Ok(paciente);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Paciente paciente)
        {
            return Ok(_service.Add(paciente));
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Paciente paciente)
        {
            _service.Update(id, paciente);
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return Ok();
        }
    }
}