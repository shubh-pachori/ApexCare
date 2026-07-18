using ApexCare.Domain.Enums;

namespace ApexCare.Application.Common.Models;

public class UserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string Timezone { get; set; } = "UTC";
}
