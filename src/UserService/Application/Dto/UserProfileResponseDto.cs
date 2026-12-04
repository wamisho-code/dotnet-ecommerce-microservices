namespace UserService.Application.Dto;

public record UserProfileResponseDto(
    string FullName,
    string Email,
    string Phone
    );