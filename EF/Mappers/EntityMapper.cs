using EF.Dtos;
using EF.Entities;

namespace EF.Mappers
{
    public static class EntityMapper
    {
        public static SpecSNoteReadDto ToReadDto(this SpecSNote entity)
        {
            return new SpecSNoteReadDto
            {
                ID = entity.ID,
                SpecificationID = entity.SpecificationID,
                SNoteVersionID = entity.SNoteVersionID,
                CAUnitID = entity.CAUnitID,
                IsValid = entity.IsValid,
                IsValidVersion = entity.IsValidVersion
            };
        }

        public static SpecSNote MapTo(this SpecSNoteDto dto, SpecSNote? entity = null)
        {
            var result = entity ?? new SpecSNote();
            if (dto.ID.HasValue)
                result.ID = dto.ID.Value;
            result.SpecificationID = dto.SpecificationID;
            result.SNoteVersionID = dto.SNoteVersionID;
            result.CAUnitID = dto.CAUnitID;
            result.IsValid = dto.IsValid;
            result.IsValidVersion = dto.IsValidVersion;
            return result;
        }

        public static SNoteVersionReadDto ToReadDto(this SNoteVersion entity)
        {
            return new SNoteVersionReadDto
            {
                ID = entity.ID,
                Version = entity.Version,
                Name = entity.Name,
                IsValid = entity.IsValid,
                IsValidVersion = entity.IsValidVersion
            };
        }

        public static SNoteVersion MapTo(this SNoteVersionDto dto, SNoteVersion? entity = null)
        {
            var result = entity ?? new SNoteVersion();
            if (dto.ID.HasValue)
                result.ID = dto.ID.Value;
            result.Version = dto.Version;
            result.Name = dto.Name;
            result.IsValid = dto.IsValid;
            result.IsValidVersion = dto.IsValidVersion;
            return result;
        }
    }
}