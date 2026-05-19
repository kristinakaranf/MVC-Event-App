using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Patient
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Imeto e zadolzitelnio")]
        public string Name { get; set; }

        [Display(Name = "Kodot na pazientot")]
        [RegularExpression(@"^\d{5}$",
            ErrorMessage = "Mora da ima 5 cifri")]
        public string PatientCode { get; set; }

        public string Gender { get; set; }

        public ICollection<PatientDoctor>? PatientDoctors { get; set; }
    }
}