using DtoModel.Instrumento;

namespace Mvc.Bussnies.InstrumentoTipoB
{
    public interface IInstrumentoTipoBussnies
    {
        Task<List<InstrumentoTipoDto>> GetAll();
    }
}