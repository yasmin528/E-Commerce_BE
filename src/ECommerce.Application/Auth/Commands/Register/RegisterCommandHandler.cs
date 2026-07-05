using ECommerce.Application.Auth.Dtos;
using ECommerce.Application.Common.Interfaces;
using MediatR;

namespace ECommerce.Application.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly IIdentityService _identityService;

    public RegisterCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken ct)
        => _identityService.RegisterAsync(request.FullName, request.Email, request.Password);
}
