using DbModel.demoDb;
using DtoModel.Instrumento;
using Microsoft.EntityFrameworkCore;
using Mvc.Repository.InstrumentoRepo.Contratos;
using Mvc.Repository.InstrumentoRepo.Mapping;

namespace Mvc.Repository.InstrumentoRepo.Implementacion
{
    public class InstrumentoRepository : IInstrumentoRepository
    {
        private readonly _demoContext _db;

        public InstrumentoRepository(_demoContext db)
        {
            _db = db;
        }

        public async Task<InstrumentoDto> Create(InstrumentoDto request)
        {
            Instrumento entity = InstrumentoMapping.ToEntity(request);
            await _db.Instrumento.AddAsync(entity);
            await _db.SaveChangesAsync();
            return InstrumentoMapping.ToDto(entity);
        }

        public async Task Delete(int id)
        {
            await _db.Instrumento.Where(x => x.Id == id).ExecuteDeleteAsync();
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public async Task<List<InstrumentoDto>> GetAll()
        {
            List<Instrumento> data = await _db.Instrumento.ToListAsync();
            return InstrumentoMapping.ToDtoList(data);
        }

        public async Task<InstrumentoDto?> GetById(int id)
        {
            Instrumento? entity = await _db.Instrumento.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (entity == null) return null;
            return InstrumentoMapping.ToDto(entity);
        }

        public async Task<InstrumentoDto> Update(InstrumentoDto request)
        {
            var entity = await _db.Instrumento.FindAsync(request.Id);

            if (entity == null)
                throw new Exception("Instrumento no encontrado");

            entity.IdTipo = request.IdTipo;
            entity.Nombre = request.Nombre;
            entity.Modelo = request.Modelo;
            entity.Material = request.Material;
            entity.Marca = request.Marca;
            entity.Precio = request.Precio;
            entity.UserUpdate = request.UserUpdate;
            entity.DateUpdate = request.DateUpdate;

            await _db.SaveChangesAsync();
            return InstrumentoMapping.ToDto(entity);
        }
    }
}