using MediatR;
using ExpensoTrack.Application.DTOs;

namespace ExpensoTrack.Application.Commands;

public record LoginCommand(LoginDto Credentials) : IRequest<AuthResponseDto>;
public record RefreshTokenCommand(RefreshTokenDto TokenInfo) : IRequest<AuthResponseDto>;
public record RegisterCommand(CreateUserDto User) : IRequest<UserDto>;
