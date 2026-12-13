using HospitalManagement.API.DTOs;
namespace HospitalManagement.API.Interfaces
{
    public interface IPatientService
    {
        string GetMessage();


        Task<List<PatientResponseDto>>GetAllPatientsAsync();
        Task<PatientResponseDto?> GetPatientByIdAsync(int id);

        Task<PatientResponseDto> CreatePatientAsync(CreatePatientDto patientDto);

        Task<PatientResponseDto?> UpdatePatientAsync(int id,UpdatePatientDto patientDto);

        Task<bool> DeletePatientAsync(int id);
    }
}
