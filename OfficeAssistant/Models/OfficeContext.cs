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
        public DbSet<staff> Staff { get; set; }
        public DbSet<StaffAvailability> StaffAvailability { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
    }
}
