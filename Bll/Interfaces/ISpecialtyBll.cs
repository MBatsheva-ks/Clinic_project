using Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bll.Interfaces
{
    public interface ISpecialtyBll
    {
        Task<List<SpecialtyDto>> GetAllAsync();
        Task<SpecialtyDto?> GetByIdAsync(int id);
        Task<SpecialtyDto> AddAsync(SpecialtyDto specialty);
        Task<bool> UpdateAsync(SpecialtyDto specialty);
        Task<bool> DeleteAsync(int id);
    }
}
