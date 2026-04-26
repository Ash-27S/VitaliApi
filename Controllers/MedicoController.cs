using Microsoft.AspNetCore.Mvc;
using VitaliAPI.Services;
using VitaliAPI.Models;
using VitaliAPI.Auth;

namespace VitaliAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicosController : ControllerBase
    {
        private readonly MedicoService _service;

        public MedicosController(MedicoService service)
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
            var medico = _service.GetById(id);
            if (medico == null) return NotFound();
            return Ok(medico);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Medico medico)
        {
            return Ok(_service.Add(medico));
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Medico medico)
        {
            _service.Update(id, medico);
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