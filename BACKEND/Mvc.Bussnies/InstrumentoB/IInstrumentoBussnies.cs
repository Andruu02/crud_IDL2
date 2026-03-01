using DtoModel.Instrumento;

namespace Mvc.Bussnies.InstrumentoB
{
    public interface IInstrumentoBussnies
    {
        Task<List<InstrumentoDto>> GetAll();
        Task<InstrumentoDto?> GetById(int id);
        Task<InstrumentoDto> Create(InstrumentoDto request);
        Task<InstrumentoDto?> Update(InstrumentoDto request);
        Task Delete(int id);
    }
}