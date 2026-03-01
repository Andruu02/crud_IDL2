using DbModel.demoDb;
using DtoModel.Instrumento;

namespace Mvc.Repository.InstrumentoTipoRepo.Mapping
{
    public static class InstrumentoTipoMapping
    {
        public static InstrumentoTipoDto ToDto(this InstrumentoTipo tipo)
        {
            return new InstrumentoTipoDto
            {
                Id = tipo.Id,
                Codigo = tipo.Codigo,
                Descripcion = tipo.Descripcion,
                UserCreate = tipo.UserCreate,
                UserUpdate = tipo.UserUpdate,
                DateCreated = tipo.DateCreated,
                DateUpdate = tipo.DateUpdate
            };
        }

        public static InstrumentoTipo ToEntity(this InstrumentoTipoDto dto)
        {
            return new InstrumentoTipo
            {
                Id = dto.Id,
                Codigo = dto.Codigo,
                Descripcion = dto.Descripcion,
                UserCreate = dto.UserCreate,
                UserUpdate = dto.UserUpdate,
                DateCreated = dto.DateCreated,
                DateUpdate = dto.DateUpdate
            };
        }

        public static List<InstrumentoTipoDto> ToDtoList(this List<InstrumentoTipo> lista)
        {
            return lista.Select(t => t.ToDto()).ToList();
        }
    }
}