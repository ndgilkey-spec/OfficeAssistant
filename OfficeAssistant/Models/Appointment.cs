//Noah Gilkey
//This model keeps track of appointment details

namespace OfficeAssistant.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public int StaffId { get; set; }
        public Staff Staff { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; }
        public DateTime AppointmentDate { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? Notes { get; set; }
        public string? Status { get; set; }
    }
}
