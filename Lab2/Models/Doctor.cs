using System.ComponentModel.DataAnnotations;

namespace Lab2.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ім'я лікаря є обов'язковим")]
        [Display(Name = "Лікар")]
        public string FullName { get; set; }

        [Display(Name = "Спеціалізація")]
        public string Specialization { get; set; }

        [Required]
        [Display(Name = "Лікарня")]
        public int HospitalId { get; set; }
        public Hospital? Hospital { get; set; }

        public ICollection<Appointment>? Appointments { get; set; }
    }
}