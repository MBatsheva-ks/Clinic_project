using Bll.Interfaces;
using Dal.Models;
using Dto;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpecialtiesController : ControllerBase
    {
        private readonly ISpecialtyBll _specialtyBll;

        public SpecialtiesController(ISpecialtyBll specialtyBll)
        {
            _specialtyBll = specialtyBll;
        }

        [HttpGet]
        public async Task<ActionResult<List<SpecialtyDto>>> GetAll()
        {
            return Ok(await _specialtyBll.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SpecialtyDto>> GetById(int id)
        {
            var specialty = await _specialtyBll.GetByIdAsync(id);
            if (specialty == null)
                return NotFound($"התמחות עם מזהה {id} לא נמצאה.");

            return Ok(specialty);
        }

        [HttpPost]
        public async Task<ActionResult<SpecialtyDto>> Create(SpecialtyDto specialty)
        {
            try
            {
                var created = await _specialtyBll.AddAsync(specialty);
                return CreatedAtAction(nameof(GetById), new { id = created.SpecialtyId }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, SpecialtyDto specialty)
        {
            if (id != specialty.SpecialtyId)
                return BadRequest("המזהה בכתובת אינו תואם למזהה בגוף הבקשה.");

            try
            {
                var updated = await _specialtyBll.UpdateAsync(specialty);
                if (!updated) return NotFound($"התמחות עם מזהה {id} לא נמצאה.");

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _specialtyBll.DeleteAsync(id);
            if (!deleted) return NotFound($"התמחות עם מזהה {id} לא נמצאה.");

            return NoContent();
        }
    }
}