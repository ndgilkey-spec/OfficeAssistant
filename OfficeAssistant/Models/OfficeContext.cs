//Noah Gilkey
//Creates and manages the db for staff and appointments

using Microsoft.EntityFrameworkCore;

namespace OfficeAssistant.Models
{
    public class OfficeContext : DbContext
    {
        public OfficeContext(DbContextOptions<OfficeContext> options) : base(options)
        {
        }
        public DbSet<Staff> Staff { get; set; }
        public DbSet<StaffAvailability> StaffAvailability { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Staff>().HasData(
                new Staff
                {
                    StaffId = 1,
                    StaffName = "Kyle Smith"
                },
                   new Staff
                   {
                       StaffId = 2,
                       StaffName = "Kylie Smith"
                   }
                );
            modelBuilder.Entity<StaffAvailability>().HasData(
                new StaffAvailability
                {
                    StaffAvailabilityId = 1,
                    StaffId = 1,
                    Day = DayOfWeek.Monday,
                    StartTime = new DateTime(2026, 12, 05, 9, 0, 0),
                    EndTime = new DateTime(2026, 12, 05, 17, 0, 0)
                },
                new StaffAvailability
                {
                    StaffAvailabilityId = 2,
                    StaffId = 2,
                    Day = DayOfWeek.Monday,
                    StartTime = new DateTime(2026, 12, 05, 10, 0, 0),
                    EndTime = new DateTime(2026, 12, 05, 18, 0, 0)
                }
            );
            modelBuilder.Entity<Client>().HasData(
                new Client
                {
                    ClientId = 1,
                    FirstName = "Noah",
                    LastName = "Smith",
                    Email = "noahsmith@test.com"
                },
                new Client
                {
                    ClientId = 2,
                    FirstName = "Zjhan",
                    LastName = "Smith",
                    Email = "zjhansmith@test.com"
                }
            );
            modelBuilder.Entity<Appointment>().HasData(
                new Appointment
                {
                    AppointmentId = 1,
                    StaffId = 1,
                    ClientId = 1,
                    AppointmentDate = new DateTime(2026, 12, 05),
                    StartTime = new DateTime(2026, 12, 05, 9, 0, 0),
                    EndTime = new DateTime(2026, 12, 05, 10, 0, 0),
                    Notes = "Test appointment",
                    Status = "Scheduled"
                },
                new Appointment
                {
                    AppointmentId = 2,
                    StaffId = 2,
                    ClientId = 2,
                    AppointmentDate = new DateTime(2026, 12, 11),
                    StartTime = new DateTime(2026, 12, 11, 10, 0, 0),
                    EndTime = new DateTime(2026, 12, 11, 11, 0, 0),
                    Notes = "Follow-up meeting",
                    Status = "Scheduled"
                }
            );
        }
    }
}
