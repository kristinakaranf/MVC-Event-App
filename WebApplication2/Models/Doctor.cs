using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Specialty { get; set; }

        // foreign key
        public int HospitalId { get; set; }

        // navigation property
        public Hospital? Hospital { get; set; }

        // many-to-many
        public ICollection<PatientDoctor>? PatientDoctors { get; set; }
    }
}