//Noah Gilkey
//This model is used to for staff information.

using System.ComponentModel.DataAnnotations;

namespace OfficeAssistant.Models
{
    public class Staff
    {
        public int StaffId { get; set; }
        [Required]
        public string StaffName { get; set; } = "";
        public string StaffEmail { get; set; } = "";
        public List<StaffAvailability> StaffAvailability { get; set; } = new();
    }
}
