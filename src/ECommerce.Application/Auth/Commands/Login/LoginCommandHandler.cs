using ECommerce.Application.Auth.Dtos;
using ECommerce.Application.Common.Interfaces;
using MediatR;

namespace ECommerce.Application.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IIdentityService _identityService;

    public LoginCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken ct)
        => _identityService.LoginAsync(request.Email, request.Password);
}
