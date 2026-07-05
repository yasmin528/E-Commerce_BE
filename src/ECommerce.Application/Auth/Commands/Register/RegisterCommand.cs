using ECommerce.Application.Auth.Dtos;
using MediatR;

namespace ECommerce.Application.Auth.Commands.Register;

public record RegisterCommand(string FullName, string Email, string Password) : IRequest<AuthResponseDto>;
