using MatchApp.Application.DTOs;
using MatchApp.Application.Interfaces;
using MatchApp.Core.Entities;
using MatchApp.Core.Interfaces;

namespace MatchApp.Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;

    public UserService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        var users = await _unitOfWork.Users.GetAllAsync();
        return users.Select(MapToDto);
    }

    public async Task<UserDto?> GetUserByIdAsync(Guid id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        return user == null ? null : MapToDto(user);
    }

    public async Task<UserDto> CreateUserAsync(CreateUserDto createUserDto)
    {
        var user = new User
        {
            FirstName = createUserDto.FirstName,
            LastName = createUserDto.LastName,
            Email = createUserDto.Email,
            ProfilePictureUrl = createUserDto.ProfilePictureUrl,
            Bio = createUserDto.Bio,
            DateOfBirth = createUserDto.DateOfBirth,
            Location = createUserDto.Location
        };

        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(user);
    }

    public async Task<UserDto?> UpdateUserAsync(Guid id, UpdateUserDto updateUserDto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null) return null;

        if (updateUserDto.FirstName != null) user.FirstName = updateUserDto.FirstName;
        if (updateUserDto.LastName != null) user.LastName = updateUserDto.LastName;
        if (updateUserDto.ProfilePictureUrl != null) user.ProfilePictureUrl = updateUserDto.ProfilePictureUrl;
        if (updateUserDto.Bio != null) user.Bio = updateUserDto.Bio;
        if (updateUserDto.DateOfBirth != null) user.DateOfBirth = updateUserDto.DateOfBirth;
        if (updateUserDto.Location != null) user.Location = updateUserDto.Location;

        await _unitOfWork.Users.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(user);
    }

    public async Task<bool> DeleteUserAsync(Guid id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null) return false;

        await _unitOfWork.Users.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private static UserDto MapToDto(User user) => new(
        user.Id,
        user.FirstName,
        user.LastName,
        user.Email,
        user.ProfilePictureUrl,
        user.Bio,
        user.DateOfBirth,
        user.Location,
        user.CreatedAt
    );
}
