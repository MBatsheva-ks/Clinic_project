using Bll.Interfaces;
using Dto;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Controllers
{
    [Route("api/[controller]")]
        [ApiController]
    public class PatientsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        private readonly IPatientBll _patientBll;

        public PatientsController(IPatientBll patientBll)
        {
            _patientBll = patientBll;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var patients = await _patientBll.GetAllPatientsAsync();
            return Ok(patients);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var patient = await _patientBll.GetPatientByIdAsync(id);
            if (patient == null) return NotFound();
            return Ok(patient);
        }

        [HttpGet("by-tz/{identityNumber}")]
        public async Task<IActionResult> GetByIdentityNumber(string identityNumber)
        {
            var patient = await _patientBll.GetPatientByIdentityNumberAsync(identityNumber);
            if (patient == null) return NotFound();
            return Ok(patient);
        }

        //[HttpGet("by-user/{userId}")]
        //public async Task<IActionResult> GetByUserId(int userId)
        //{
        //    var patient = await _patientBll.GetPatientByUserIdAsync(userId);
        //    if (patient == null) return NotFound();
        //    return Ok(patient);
        //}

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] PatientDto patientDto)
        {
            try
            {
                var created = await _patientBll.AddPatientAsync(patientDto);
                return CreatedAtAction(nameof(GetById), new { id = created.PatientId }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PatientDto patientDto)
        {
            if (id != patientDto.PatientId) return BadRequest("אי התאמה במזהה הפציינט.");

            var updated = await _patientBll.UpdatePatientAsync(patientDto);
            if (!updated) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _patientBll.DeletePatientAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
