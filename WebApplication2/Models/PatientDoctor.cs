namespace WebApplication2.Models;

public class PatientDoctor
{
    //many to many table
    public int PatientId { get; set; }

    public Patient Patient { get; set; }

    public int DoctorId { get; set; }

    public Doctor Doctor { get; set; }
}