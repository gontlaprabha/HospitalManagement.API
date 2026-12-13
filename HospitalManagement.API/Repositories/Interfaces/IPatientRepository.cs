using HospitalManagement.API.Models;
namespace HospitalManagement.API.Repositories.Interfaces
{
    public interface IPatientRepository
    {
        Task<List<Patient>> GetAllAsync();
    }
}
