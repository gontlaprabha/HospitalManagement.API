using HospitalManagement.API.Data;
using HospitalManagement.API.DTOs;
using HospitalManagement.API.Interfaces;
using HospitalManagement.API.Models;
using Microsoft.EntityFrameworkCore;
using HospitalManagement.API.Repositories.Interfaces;

namespace HospitalManagement.API.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;
        private readonly HospitalDbContext _context;

        public PatientService( HospitalDbContext context , IPatientRepository patientRepository)
        {
            _context = context;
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
            var patient = await _context.Patients
                .Where(p => p.PatientId == id)
                .Select(p => new PatientResponseDto
                {
                    PatientId = p.PatientId,
                    Name = p.Name,
                    Age = p.Age,
                    Gender = p.Gender,
                    PhoneNumber = p.PhoneNumber
                })
                .FirstOrDefaultAsync();

            return patient;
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

            _context.Patients.Add(patient);

            await _context.SaveChangesAsync();

            return new PatientResponseDto
            {
                PatientId = patient.PatientId,
                Name = patient.Name,
                Age = patient.Age,
                Gender = patient.Gender,
                PhoneNumber = patient.PhoneNumber
            };
        }

        public async Task<PatientResponseDto?> UpdatePatientAsync(int id,UpdatePatientDto patientDto)
        {
            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.PatientId == id);

            if (patient == null)
            {
                return null;
            }

            patient.Name = patientDto.Name;
            patient.Age = patientDto.Age;
            patient.Gender = patientDto.Gender;
            patient.PhoneNumber = patientDto.PhoneNumber;

            await _context.SaveChangesAsync();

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
            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.PatientId == id);

            if (patient == null)
            {
                return false;
            }

            _context.Patients.Remove(patient);

            await _context.SaveChangesAsync();

            return true;
        }


    }
}