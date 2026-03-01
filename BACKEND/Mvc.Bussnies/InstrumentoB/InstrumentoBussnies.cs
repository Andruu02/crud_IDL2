using DtoModel.Instrumento;
using Mvc.Repository.InstrumentoRepo.Contratos;

namespace Mvc.Bussnies.InstrumentoB
{
    public class InstrumentoBussnies : IInstrumentoBussnies
    {
        private readonly IInstrumentoRepository _repo;

        public InstrumentoBussnies(IInstrumentoRepository repo)
        {
            _repo = repo;
        }

        public async Task<InstrumentoDto> Create(InstrumentoDto request)
        {
            return await _repo.Create(request);
        }

        public async Task Delete(int id)
        {
            await _repo.Delete(id);
        }

        public async Task<List<InstrumentoDto>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<InstrumentoDto?> GetById(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task<InstrumentoDto?> Update(InstrumentoDto request)
        {
            InstrumentoDto? existe = await _repo.GetById(request.Id);
            if (existe == null) throw new Exception("Instrumento a actualizar no existe");
            return await _repo.Update(request);
        }
    }
}