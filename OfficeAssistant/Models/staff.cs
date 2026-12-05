//Noah Gilkey
//This model is used to for staff information.

using System.ComponentModel.DataAnnotations;

namespace OfficeAssistant.Models
{
    public class staff
    {
        public int staffId { get; set; }
        [Required]
        public string staffName { get; set; } = "";
        public string staffEmail { get; set; } = "";
        public List<staffAvailability> staffAvailability { get; set; } = new();
    }
}
