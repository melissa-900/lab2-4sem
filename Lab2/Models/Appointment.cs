using System.ComponentModel.DataAnnotations;

namespace Lab2.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Оберіть лікаря")]
        [Display(Name = "Лікар")]
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        [Required(ErrorMessage = "Оберіть пацієнта")]
        [Display(Name = "Пацієнт")]
        public int PatientId { get; set; }
        public Patient? Patient { get; set; }

        [Required(ErrorMessage = "Вкажіть дату та час прийому")]
        [Display(Name = "Дата та час")]
        public DateTime? AppointmentDate { get; set; }

        [Display(Name = "Скарги / Примітки")]
        public string? Notes { get; set; }
    }
}