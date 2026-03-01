using DtoModel.Instrumento;
using Mvc.Repository.General.Contratos;

namespace Mvc.Repository.InstrumentoRepo.Contratos
{
    public interface IInstrumentoRepository : ICrudRepository<InstrumentoDto>, IDisposable
    {
    }
}