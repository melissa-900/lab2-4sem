using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Lab2.Data;
using Lab2.Models;
using Lab2.Services;

namespace Lab2.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly IAppointmentService _appointmentService;
        private readonly AppDbContext _context;

        public AppointmentsController(IAppointmentService appointmentService, AppDbContext context)
        {
            _appointmentService = appointmentService;
            _context = context;
        }

        public async Task<IActionResult> Index(int? filterDoctorId, string searchPatientName)
        {
            var appointments = await _appointmentService.GetAppointmentsAsync();

            ViewBag.DoctorsList = new SelectList(_context.Doctors, "Id", "FullName", filterDoctorId);
            ViewBag.CurrentSearch = searchPatientName;

            if (filterDoctorId.HasValue)
            {
                appointments = appointments.Where(a => a.DoctorId == filterDoctorId.Value);
            }

            if (!string.IsNullOrEmpty(searchPatientName))
            {
                appointments = appointments.Where(a => a.Patient != null &&
                    a.Patient.FullName.Contains(searchPatientName, StringComparison.OrdinalIgnoreCase));
            }

            return View(appointments);
        }

        public IActionResult Create()
        {
            PopulateDropdownLists();
            return View();
        }

        public async Task<IActionResult> Upsert(int? id)
        {
            Appointment appointment = new Appointment();

            if (id == null)
            {
                PopulateDropdownLists();
                return View(appointment);
            }

            appointment = await _appointmentService.GetAppointmentByIdAsync(id.Value);
            if (appointment == null) return NotFound();

            PopulateDropdownLists(appointment.DoctorId, appointment.PatientId);
            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(Appointment appointment)
        {
            if (appointment.AppointmentDate < DateTime.Now.AddMinutes(-5) && appointment.Id == 0)
            {
                ModelState.AddModelError("AppointmentDate", "Не можна створити запис на минулий час.");
            }

            if (appointment.AppointmentDate.HasValue)
            {
                var allAppointments = await _appointmentService.GetAppointmentsAsync();

                bool isTimeSlotBusy = allAppointments.Any(a =>
                    a.DoctorId == appointment.DoctorId &&
                    a.AppointmentDate == appointment.AppointmentDate &&
                    a.Id != appointment.Id);

                if (isTimeSlotBusy)
                {
                    ModelState.AddModelError("AppointmentDate", "Цей час у лікаря вже зайнятий іншим пацієнтом.");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (appointment.Id == 0)
                    {
                        await _appointmentService.CreateAppointmentAsync(appointment);
                    }
                    else
                    {
                        await _appointmentService.UpdateAppointmentAsync(appointment);
                    }
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Помилка в опрацюванні запиту. Спробуйте пізніше.");
                }
            }

            PopulateDropdownLists(appointment.DoctorId, appointment.PatientId);
            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _appointmentService.CreateAppointmentAsync(appointment);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Помилка в опрацюванні запиту. Спробуйте пізніше.");
                }
            }
            PopulateDropdownLists(appointment.DoctorId, appointment.PatientId);
            return View(appointment);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var appointment = await _appointmentService.GetAppointmentByIdAsync(id.Value);
            if (appointment == null) return NotFound();

            PopulateDropdownLists(appointment.DoctorId, appointment.PatientId);
            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Appointment appointment)
        {
            if (id != appointment.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _appointmentService.UpdateAppointmentAsync(appointment);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Помилка в опрацюванні запиту при збереженні змін.");
                }
            }
            PopulateDropdownLists(appointment.DoctorId, appointment.PatientId);
            return View(appointment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _appointmentService.DeleteAppointmentAsync(id);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Помилка в опрацюванні запиту при видаленні.";
            }
            return RedirectToAction(nameof(Index));
        }

        private void PopulateDropdownLists(object? selectedDoctor = null, object? selectedPatient = null)
        {
            var doctors = _context.Doctors.Include(d => d.Hospital)
                .Select(d => new {
                    Id = d.Id,
                    DisplayInfo = $"{d.FullName} ({d.Specialization} — {d.Hospital.Name})"
                }).ToList();

            ViewBag.Doctors = new SelectList(doctors, "Id", "DisplayInfo", selectedDoctor);
            ViewBag.Patients = new SelectList(_context.Patients, "Id", "FullName", selectedPatient);
        }
    }
}