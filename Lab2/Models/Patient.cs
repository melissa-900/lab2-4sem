using System.ComponentModel.DataAnnotations;

namespace Lab2.Models
{
    public class Patient
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ім'я пацієнта обов'язкове")]
        [Display(Name = "Пацієнт")]
        public string FullName { get; set; }

        public ICollection<Appointment>? Appointments { get; set; }
    }
}