using Dto;
using SpecialtyEntity = Dal.Models.Specialty;

namespace Dal.Converters
{
    public static class SpecialtyConverter
    {
        // המרה מישות DB ל-DTO
        public static SpecialtyDto ToDto(this SpecialtyEntity entity)
        {
            return new SpecialtyDto
            {
                SpecialtyId = entity.SpecialtyId,
                SpecialtyName = entity.SpecialtyName,
                Description = entity.Description
            };
        }

        // המרה מרשימת ישויות DB לרשימת DTO
        public static List<SpecialtyDto> ToDtoList(this IEnumerable<SpecialtyEntity> entities)
        {
            return entities.Select(e => e.ToDto()).ToList();
        }

        // המרה מ-DTO לישות DB (עבור הוספה)
        public static SpecialtyEntity ToEntity(this SpecialtyDto dto)
        {
            return new SpecialtyEntity
            {
                SpecialtyId = dto.SpecialtyId,
                SpecialtyName = dto.SpecialtyName,
                Description = dto.Description
            };
        }
    }
}