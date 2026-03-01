using DtoModel.Instrumento;
using Microsoft.AspNetCore.Mvc;
using Mvc.Bussnies.InstrumentoTipoB;

namespace Mvc.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstrumentoTipoController : ControllerBase
    {
        private readonly IInstrumentoTipoBussnies _bussnies;

        public InstrumentoTipoController(IInstrumentoTipoBussnies bussnies)
        {
            _bussnies = bussnies;
        }

        [HttpGet]
        public async Task<ActionResult<List<InstrumentoTipoDto>>> Get()
        {
            return Ok(await _bussnies.GetAll());
        }
    }
}