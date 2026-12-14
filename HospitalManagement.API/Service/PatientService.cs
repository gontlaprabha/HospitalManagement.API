using HospitalManagement.API.DTOs;
using HospitalManagement.API.Interfaces;
using HospitalManagement.API.Models;
using HospitalManagement.API.Repositories.Interfaces;

namespace HospitalManagement.API.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;

        public PatientService(IPatientRepository patientRepository)
        {
            
            _patientRepository = patientRepository;
        }

        public string GetMessage()
        {
            return "Patient service is working!";
        }

        public async Task<List<PatientResponseDto>> GetAllPatientsAsync()
        {
            var patients = await _patientRepository.GetAllAsync();

            return patients.Select(p => new PatientResponseDto
            {
                PatientId = p.PatientId,
                Name = p.Name,
                Age = p.Age,
                Gender = p.Gender,
                PhoneNumber = p.PhoneNumber
            }).ToList();
        }

        public async Task<PatientResponseDto?> GetPatientByIdAsync(int id)
        {
            var patient = await _patientRepository.GetByIdAsync(id);

            if (patient == null)
            {
                return null;
            }

            return new PatientResponseDto
            {
                PatientId = patient.PatientId,
                Name = patient.Name,
                Age = patient.Age,
                Gender = patient.Gender,
                PhoneNumber = patient.PhoneNumber
            };
        }
        public async Task<PatientResponseDto> CreatePatientAsync(
     CreatePatientDto patientDto)
        {
            var patient = new Patient
            {
                Name = patientDto.Name,
                Age = patientDto.Age,
                Gender = patientDto.Gender,
                PhoneNumber = patientDto.PhoneNumber
            };

            var createdPatient = await _patientRepository.AddAsync(patient);

            return new PatientResponseDto
            {
                PatientId = createdPatient.PatientId,
                Name = createdPatient.Name,
                Age = createdPatient.Age,
                Gender = createdPatient.Gender,
                PhoneNumber = createdPatient.PhoneNumber
            };
        }

        public async Task<PatientResponseDto?> UpdatePatientAsync(
    int id,
    UpdatePatientDto patientDto)
        {
            var updatedPatient = new Patient
            {
                Name = patientDto.Name,
                Age = patientDto.Age,
                Gender = patientDto.Gender,
                PhoneNumber = patientDto.PhoneNumber
            };

            var patient = await _patientRepository.UpdateAsync(id, updatedPatient);

            if (patient == null)
            {
                return null;
            }

            return new PatientResponseDto
            {
                PatientId = patient.PatientId,
                Name = patient.Name,
                Age = patient.Age,
                Gender = patient.Gender,
                PhoneNumber = patient.PhoneNumber
            };
        }

        public async Task<bool> DeletePatientAsync(int id)
        {
            return await _patientRepository.DeleteAsync(id);
        }




    }
}