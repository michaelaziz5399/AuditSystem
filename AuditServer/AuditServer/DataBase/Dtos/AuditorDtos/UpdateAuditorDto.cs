using System.ComponentModel.DataAnnotations;

namespace AuditServer.DataBase.Dtos.AuditorDtos
{
    public class UpdateAuditorDto
    {
        [Required]
        public string Id { get; set; } = string.Empty; 

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string EmployeeCode { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public decimal Kpi {get; set; }
        public List<int> RegionIds { get; set; } = new ();
    }
}
