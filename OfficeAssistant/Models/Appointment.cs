//Noah Gilkey
//This model keeps track of appointment details

namespace OfficeAssistant.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public int StaffId { get; set; }
        public int ClientId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string? Notes { get; set; }
        public string? Status { get; set; }
    }
}
