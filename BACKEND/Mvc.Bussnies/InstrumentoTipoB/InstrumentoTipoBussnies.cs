using DtoModel.Instrumento;
using Mvc.Repository.InstrumentoTipoRepo.Contratos;

namespace Mvc.Bussnies.InstrumentoTipoB
{
    public class InstrumentoTipoBussnies : IInstrumentoTipoBussnies
    {
        private readonly IInstrumentoTipoRepository _repo;

        public InstrumentoTipoBussnies(IInstrumentoTipoRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<InstrumentoTipoDto>> GetAll()
        {
            return await _repo.GetAll();
        }
    }
}