using IBll;
using Dto;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorBll _doctorBll;

        public DoctorsController(IDoctorBll doctorBll)
        {
            _doctorBll = doctorBll;
        }

        [HttpGet]
        public async Task<ActionResult<List<DoctorDto>>> GetAll([FromQuery] int? specialtyId)
        {
            return Ok(await _doctorBll.GetAllAsync(specialtyId));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<DoctorDto>> GetById(int id)
        {
            var doctor = await _doctorBll.GetByIdAsync(id);
            if (doctor == null)
                return NotFound($"רופא עם מזהה {id} לא נמצא.");

            return Ok(doctor);
        }
    }
}