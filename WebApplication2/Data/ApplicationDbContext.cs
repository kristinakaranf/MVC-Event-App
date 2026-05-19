using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

namespace WebApplication2.Data
{
    public class ApplicationDbContext : DbContext // klasa koja komunicira so baza
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Hospital> Hospitals { get; set; }// tabeli za bolnici 

        public DbSet<Doctor> Doctors { get; set; }// tabeli za doktori

        public DbSet<Patient> Patients { get; set; }//tabeli za pacienti
        
        public DbSet<PatientDoctor> PatientDoctors { get; set; }// kazuva deka ova e tabela vo baza
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PatientDoctor>()
                .HasKey(x => new
                {
                    x.PatientId,
                    x.DoctorId
                });

            base.OnModelCreating(modelBuilder);
        }
    }
}