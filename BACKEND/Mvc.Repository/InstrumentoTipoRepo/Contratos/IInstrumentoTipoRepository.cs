using DtoModel.Instrumento;
using Mvc.Repository.General.Contratos;

namespace Mvc.Repository.InstrumentoTipoRepo.Contratos
{
    public interface IInstrumentoTipoRepository : ICrudRepository<InstrumentoTipoDto>, IDisposable
    {
    }
}