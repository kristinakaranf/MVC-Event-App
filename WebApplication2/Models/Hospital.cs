using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Hospital
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Address { get; set; }

        public string ImageUrl { get; set; }

        public ICollection<Doctor>? Doctors { get; set; }
    }
}