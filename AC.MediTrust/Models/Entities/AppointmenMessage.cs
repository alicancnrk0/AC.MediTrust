using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AC.MediTrust.Models.Entities
{
    [Table("AppointmenMessages")]
    public class AppointmenMessage
    {
        [Key]
        public Guid Id { get; set; }
        public string? FullName { get; set; }
        public string? EmailAddress { get; set; }
        public string? PhoneNumber { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid DoctorId { get; set; }
        public DateTime? BookingDate { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public string? Message { get; set; }

    }
}
