using Microsoft.EntityFrameworkCore;
namespace EF_task
{
    public enum AppointmentStatus
    {
        Scheduled,
        Completed,
        Cancelled
    }
    public class Patient
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } 
        public string Phone { get; set; } 
        public string Email { get; set; }
        public string Address { get; set; }
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }

    public class Doctor
    {
        public int Id { get; set; }
        public string FullName { get; set; } 
        public string Specialty { get; set; } 
        public string Phone { get; set; } 
        public string Email { get; set; }
        public decimal ConsultationFee { get; set; }
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }

    public class Appointment
    {
        public int Id { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Reason { get; set; }
        public string Notes { get; set; }
        public AppointmentStatus Status { get; set; } 
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public Patient Patient { get; set; } 
        public Doctor Doctor { get; set; } 
    }
    public class ClinicDbContext : DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options)
        {
        }

        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
    }

    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
