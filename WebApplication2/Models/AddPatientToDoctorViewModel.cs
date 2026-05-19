namespace WebApplication2.Models
{
    public class AddPatientToDoctorViewModel
    {
        public int DoctorId { get; set; }

        public int PatientId { get; set; }

        public Doctor? Doctor { get; set; }

        public List<Patient>? Patients { get; set; }
    }
}