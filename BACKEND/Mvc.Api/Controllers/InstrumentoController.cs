using DtoModel.Instrumento;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mvc.Bussnies.InstrumentoB;

namespace Mvc.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class InstrumentoController : ControllerBase
    {
        private readonly IInstrumentoBussnies _bussnies;

        public InstrumentoController(IInstrumentoBussnies bussnies)
        {
            _bussnies = bussnies;
        }

        [HttpGet]
        public async Task<ActionResult<List<InstrumentoDto>>> GetAll()
        {
            return Ok(await _bussnies.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InstrumentoDto>> GetById(int id)
        {
            InstrumentoDto? instrumento = await _bussnies.GetById(id);
            if (instrumento == null)
                return NotFound(new { message = "Instrumento no encontrado" });
            return Ok(instrumento);
        }

        [HttpPost]
        public async Task<ActionResult<InstrumentoDto>> Create([FromBody] InstrumentoDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            InstrumentoDto result = await _bussnies.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut]
        public async Task<ActionResult<InstrumentoDto>> Update([FromBody] InstrumentoDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            InstrumentoDto? result = await _bussnies.Update(request);
            if (result == null)
                return NotFound(new { message = "Instrumento no encontrado" });
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            InstrumentoDto? instrumento = await _bussnies.GetById(id);
            if (instrumento == null)
                return NotFound(new { message = "Instrumento no encontrado" });
            await _bussnies.Delete(id);
            return NoContent();
        }
    }
}