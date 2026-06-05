using Lab2.Data.Repositories;
using Lab2.Models;
using Microsoft.Extensions.Logging;

namespace Lab2.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _repository;
        private readonly ILogger<AppointmentService> _logger;

        public AppointmentService(IAppointmentRepository repository, ILogger<AppointmentService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsAsync() =>
            await _repository.GetAllAsync();

        public async Task<Appointment?> GetAppointmentByIdAsync(int id) =>
            await _repository.GetByIdAsync(id);

        public async Task CreateAppointmentAsync(Appointment appointment)
        {
            try
            {
                await _repository.AddAsync(appointment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Критична помилка при створенні запису для лікаря {DoctorId}", appointment.DoctorId);
                throw new ApplicationException("Помилка в опрацюванні запиту", ex);
            }
        }

        public async Task UpdateAppointmentAsync(Appointment appointment)
        {
            try { await _repository.UpdateAsync(appointment); }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Помилка оновлення запису з ID {Id}", appointment.Id);
                throw new ApplicationException("Помилка в опрацюванні запиту", ex);
            }
        }

        public async Task DeleteAppointmentAsync(int id)
        {
            try { await _repository.DeleteAsync(id); }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Помилка видалення запису з ID {Id}", id);
                throw new ApplicationException("Помилка в опрацюванні запиту", ex);
            }
        }
    }
}