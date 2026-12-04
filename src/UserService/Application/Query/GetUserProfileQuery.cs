using MediatR;
using UserService.Application.Dto;

namespace UserService.Application.Query;

public record GetUserProfileQuery(Guid id):IRequest<UserProfileResponseDto>;