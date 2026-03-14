namespace LoanManagement.API.DTOs.Auth;

public class AuthResponseDto
{
    public required string Token { get; set; }
    public DateTime ExpiresAt { get; set; }
    public required string Email { get; set; }
    public required string Name { get; set; }
}