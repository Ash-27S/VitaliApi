using Microsoft.AspNetCore.Mvc;
using VitaliAPI.Services;
using VitaliAPI.Models;
using VitaliAPI.Auth;

namespace VitaliAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HistorialClinicoController : ControllerBase
    {
        private readonly HistorialClinicoService _service;

        public HistorialClinicoController(HistorialClinicoService service)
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
            var historial = _service.GetById(id);
            if (historial == null) return NotFound();
            return Ok(historial);
        }

        [HttpPost]
        public IActionResult Post([FromBody] HistorialClinico historial)
        {
            return Ok(_service.Add(historial));
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] HistorialClinico historial)
        {
            _service.Update(id, historial);
            return Ok();
        }
    }
}