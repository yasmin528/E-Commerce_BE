using ECommerce.Application.Auth.Dtos;

namespace ECommerce.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<AuthResponseDto> RegisterAsync(string fullName, string email, string password);
    Task<AuthResponseDto> LoginAsync(string email, string password);
}
