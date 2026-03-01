using DbModel.demoDb;
using DtoModel.Instrumento;

namespace Mvc.Repository.InstrumentoRepo.Mapping
{
    public static class InstrumentoMapping
    {
        public static InstrumentoDto ToDto(this Instrumento instrumento)
        {
            return new InstrumentoDto
            {
                Id = instrumento.Id,
                IdTipo = instrumento.IdTipo,
                Nombre = instrumento.Nombre,
                Modelo = instrumento.Modelo,
                Material = instrumento.Material,
                Marca = instrumento.Marca,
                Precio = instrumento.Precio,
                UserCreate = instrumento.UserCreate,
                UserUpdate = instrumento.UserUpdate,
                DateCreated = instrumento.DateCreated,
                DateUpdate = instrumento.DateUpdate
            };
        }

        public static Instrumento ToEntity(this InstrumentoDto dto)
        {
            return new Instrumento
            {
                Id = dto.Id,
                IdTipo = dto.IdTipo,
                Nombre = dto.Nombre,
                Modelo = dto.Modelo,
                Material = dto.Material,
                Marca = dto.Marca,
                Precio = dto.Precio,
                UserCreate = dto.UserCreate,
                UserUpdate = dto.UserUpdate,
                DateCreated = dto.DateCreated,
                DateUpdate = dto.DateUpdate
            };
        }

        public static List<InstrumentoDto> ToDtoList(this List<Instrumento> lista)
        {
            return lista.Select(i => i.ToDto()).ToList();
        }

        public static List<Instrumento> ToEntityList(this List<InstrumentoDto> lista)
        {
            return lista.Select(i => i.ToEntity()).ToList();
        }
    }
}