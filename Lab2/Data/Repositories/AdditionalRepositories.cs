using Lab2.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab2.Data.Repositories
{
    public class HospitalRepository : IHospitalRepository
    {
        private readonly AppDbContext _context;
        public HospitalRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Hospital>> GetAllAsync() => await _context.Hospitals.ToListAsync();
        public async Task<Hospital?> GetByIdAsync(int id) => await _context.Hospitals.FindAsync(id);
        public async Task AddAsync(Hospital hospital) { await _context.Hospitals.AddAsync(hospital); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Hospital hospital) { _context.Hospitals.Update(hospital); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id) { var item = await _context.Hospitals.FindAsync(id); if (item != null) { _context.Hospitals.Remove(item); await _context.SaveChangesAsync(); } }
    }

    public class DoctorRepository : IDoctorRepository
    {
        private readonly AppDbContext _context;
        public DoctorRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Doctor>> GetAllAsync() => await _context.Doctors.Include(d => d.Hospital).ToListAsync();
        public async Task<Doctor?> GetByIdAsync(int id) => await _context.Doctors.Include(d => d.Hospital).FirstOrDefaultAsync(d => d.Id == id);
        public async Task AddAsync(Doctor doctor) { await _context.Doctors.AddAsync(doctor); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Doctor doctor) { _context.Doctors.Update(doctor); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id) { var item = await _context.Doctors.FindAsync(id); if (item != null) { _context.Doctors.Remove(item); await _context.SaveChangesAsync(); } }
    }

    public class PatientRepository : IPatientRepository
    {
        private readonly AppDbContext _context;
        public PatientRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Patient>> GetAllAsync() => await _context.Patients.ToListAsync();
        public async Task<Patient?> GetByIdAsync(int id) => await _context.Patients.FindAsync(id);
        public async Task AddAsync(Patient patient) { await _context.Patients.AddAsync(patient); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(Patient patient) { _context.Patients.Update(patient); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id) { var item = await _context.Patients.FindAsync(id); if (item != null) { _context.Patients.Remove(item); await _context.SaveChangesAsync(); } }
    }
}