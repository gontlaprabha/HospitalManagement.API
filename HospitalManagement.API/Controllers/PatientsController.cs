
using Microsoft.AspNetCore.Mvc;
using HospitalManagement.API.Models;
using Microsoft.EntityFrameworkCore;
using HospitalManagement.API.DTOs;
using HospitalManagement.API.Interfaces;


namespace HospitalManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPatients()
        {
            var patients = await _patientService.GetAllPatientsAsync();

            return Ok(patients);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePatient(CreatePatientDto patientDto)
        {
            var patient = await _patientService.CreatePatientAsync(patientDto);

            return CreatedAtAction(
                nameof(GetPatientById),
                new { id = patient.PatientId },
                patient
            );
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);

            if (patient == null)
            {
                return NotFound("Patient not found");
            }

            return Ok(patient);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(
    int id,
    UpdatePatientDto patientDto)
        {
            var patient = await _patientService.UpdatePatientAsync(id, patientDto);

            if (patient == null)
            {
                return NotFound("Patient not found");
            }

            return Ok(patient);
        }


        [HttpDelete("{id}")]

        public async Task<IActionResult> DeletePatient(int id)
        {
            var isDeleted = await _patientService.DeletePatientAsync(id);

            if (!isDeleted)
            {
                return NotFound("Patient not found");
            }

            return Ok("Patient deleted successfully");
        }



    }
}
