//Noah Gilkey
//This model us used for each staff memebers working times to determin availability

namespace OfficeAssistant.Models
{
    public class StaffAvailability
    {
        public int StaffAvailabilityId { get; set; }
        public int StaffId { get; set; }
        public DayOfWeek Day { get; set; }

        //used to track working hours staff is working
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

    }
}
