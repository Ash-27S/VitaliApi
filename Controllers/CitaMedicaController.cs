using Microsoft.AspNetCore.Mvc;
using VitaliAPI.Services;
using VitaliAPI.Models;
using VitaliAPI.Auth;

namespace VitaliAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CitasMedicaController : ControllerBase
    {
        private readonly CitaMedicaService _service;

        public CitasMedicaController(CitaMedicaService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var cita = _service.GetById(id);
            if (cita == null) return NotFound();
            return Ok(cita);
        }

        [HttpPost]
        public IActionResult Post([FromBody] CitaMedica cita)
        {
            return Ok(_service.Add(cita));
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] CitaMedica cita)
        {
            _service.Update(id, cita);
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