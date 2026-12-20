namespace AuditServer.DataBase.Dtos.AuditorDtos
{
    public class AuditorDetailsResponseDto : AuditorResponseDto
    {
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
    }
}
