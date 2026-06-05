using System.ComponentModel.DataAnnotations;

namespace Lab2.Models
{
    public class Hospital
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва лікарні обов'язкова")]
        [Display(Name = "Назва закладу")]
        public string Name { get; set; }

        [Display(Name = "Адреса")]
        public string Address { get; set; }

        public ICollection<Doctor>? Doctors { get; set; }
    }
}