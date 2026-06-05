using Lab2.Models;
using Lab2.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab2.Controllers
{
    public class PatientsController : Controller
    {
        private readonly IPatientService _service;
        public PatientsController(IPatientService service) => _service = service;

        public async Task<IActionResult> Index() => View(await _service.GetAllAsync());

        public async Task<IActionResult> Upsert(int? id) =>
            id == null ? View(new Patient()) : View(await _service.GetByIdAsync(id.Value) ?? new Patient());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(Patient patient)
        {
            var allPatients = await _service.GetAllAsync();
            if (allPatients.Any(p => p.FullName.Trim().Equals(patient.FullName?.Trim(), StringComparison.OrdinalIgnoreCase) && p.Id != patient.Id))
            {
                ModelState.AddModelError("FullName", "Пацієнт з таким ПІБ вже існує в цій системі.");
            }

            if (!ModelState.IsValid) return View(patient);
            await _service.SaveAsync(patient);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost] public async Task<IActionResult> Delete(int id) { await _service.DeleteAsync(id); return RedirectToAction(nameof(Index)); }
    }
}