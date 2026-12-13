using Dto;
using DoctorEntity = Dal.Models.Doctor;

namespace Dal.Converters
{
    public static class DoctorConverter
    {
        public static DoctorDto ToDto(this DoctorEntity entity)
        {
            return new DoctorDto
            {
                DoctorId = entity.DoctorId,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                LicenseNumber = entity.LicenseNumber,
                Phone = entity.Phone,
                SpecialtyId = entity.SpecialtyId,
                SpecialtyName = entity.Specialty?.SpecialtyName,
                ConsultationFee = entity.ConsultationFee,
                IsActive = entity.IsActive
            };
        }

        public static List<DoctorDto> ToDtoList(this IEnumerable<DoctorEntity> entities)
        {
            return entities.Select(e => e.ToDto()).ToList();
        }
    }
}