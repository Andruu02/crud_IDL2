using DbModel.demoDb;
using DtoModel.Instrumento;
using Microsoft.EntityFrameworkCore;
using Mvc.Repository.InstrumentoTipoRepo.Contratos;
using Mvc.Repository.InstrumentoTipoRepo.Mapping;

namespace Mvc.Repository.InstrumentoTipoRepo.Implementacion
{
    public class InstrumentoTipoRepository : IInstrumentoTipoRepository
    {
        private readonly _demoContext _db;

        public InstrumentoTipoRepository(_demoContext db)
        {
            _db = db;
        }

        public Task<InstrumentoTipoDto> Create(InstrumentoTipoDto request) => throw new NotImplementedException();
        public Task Delete(int id) => throw new NotImplementedException();
        public Task<InstrumentoTipoDto?> GetById(int id) => throw new NotImplementedException();
        public Task<InstrumentoTipoDto> Update(InstrumentoTipoDto request) => throw new NotImplementedException();

        public async Task<List<InstrumentoTipoDto>> GetAll()
        {
            List<InstrumentoTipo> data = await _db.InstrumentoTipo.ToListAsync();
            return InstrumentoTipoMapping.ToDtoList(data);
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}