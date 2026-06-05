using Lab2.Models;

namespace Lab2.Services
{
    public interface IHospitalService { Task<IEnumerable<Hospital>> GetAllAsync(); Task<Hospital?> GetByIdAsync(int id); Task SaveAsync(Hospital hospital); Task DeleteAsync(int id); }
    public interface IDoctorService { Task<IEnumerable<Doctor>> GetAllAsync(); Task<Doctor?> GetByIdAsync(int id); Task SaveAsync(Doctor doctor); Task DeleteAsync(int id); }
    public interface IPatientService { Task<IEnumerable<Patient>> GetAllAsync(); Task<Patient?> GetByIdAsync(int id); Task SaveAsync(Patient patient); Task DeleteAsync(int id); }
}