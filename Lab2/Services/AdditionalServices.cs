using Lab2.Data.Repositories;
using Lab2.Models;

namespace Lab2.Services
{
    public class HospitalService : IHospitalService
    {
        private readonly IHospitalRepository _repo;
        public HospitalService(IHospitalRepository repo) => _repo = repo;
        public async Task<IEnumerable<Hospital>> GetAllAsync() => await _repo.GetAllAsync();
        public async Task<Hospital?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);
        public async Task SaveAsync(Hospital hospital) { try { if (hospital.Id == 0) await _repo.AddAsync(hospital); else await _repo.UpdateAsync(hospital); } catch { throw new ApplicationException("Помилка обробки запиту лікарні"); } }
        public async Task DeleteAsync(int id) { try { await _repo.DeleteAsync(id); } catch { throw new ApplicationException("Помилка видалення"); } }
    }

    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _repo;
        public DoctorService(IDoctorRepository repo) => _repo = repo;
        public async Task<IEnumerable<Doctor>> GetAllAsync() => await _repo.GetAllAsync();
        public async Task<Doctor?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);
        public async Task SaveAsync(Doctor doctor) { try { if (doctor.Id == 0) await _repo.AddAsync(doctor); else await _repo.UpdateAsync(doctor); } catch { throw new ApplicationException("Помилка обробки запиту лікаря"); } }
        public async Task DeleteAsync(int id) { try { await _repo.DeleteAsync(id); } catch { throw new ApplicationException("Помилка видалення"); } }
    }

    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _repo;
        public PatientService(IPatientRepository repo) => _repo = repo;
        public async Task<IEnumerable<Patient>> GetAllAsync() => await _repo.GetAllAsync();
        public async Task<Patient?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);
        public async Task SaveAsync(Patient patient) { try { if (patient.Id == 0) await _repo.AddAsync(patient); else await _repo.UpdateAsync(patient); } catch { throw new ApplicationException("Помилка обробки запиту пацієнта"); } }
        public async Task DeleteAsync(int id) { try { await _repo.DeleteAsync(id); } catch { throw new ApplicationException("Помилка видалення"); } }
    }
}