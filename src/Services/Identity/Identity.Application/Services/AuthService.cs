using Identity.Application.DTOs;
using Identity.Application.Interfaces;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Common.Exceptions;

namespace Identity.Application.Services;

/// <summary>
/// Application service handling authentication and user management operations.
/// </summary>
public class AuthService
{
    //constructor injection of dependencies
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher _passwordHasher;

    public AuthService(IUserRepository userRepository, ITokenService tokenService, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
    }

    public async Task<UserResponse> RegisterAsync(RegisterRequest request)
    {
        var username = request.Username.Trim();
        var email = request.Email.Trim();

        if (await _userRepository.ExistsByUsernameAsync(username))
        {
            throw new BadRequestException($"Username '{username}' is already taken.");
        }

        if (await _userRepository.ExistsByEmailAsync(email))
        {
            throw new BadRequestException($"Email '{email}' is already registered.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            Email = email,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            Role = UserRole.Candidate,
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user);
        var token = _tokenService.GenerateToken(user);

        return MapToUserResponse(user, token);
    }

    public async Task<UserResponse> LoginAsync(LoginRequest request)
    {
        var identifier = request.UsernameOrEmail.Trim();
        var user = await _userRepository.GetByUsernameOrEmailAsync(identifier);
        if (user == null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid username/email or password.");
        }

        var token = _tokenService.GenerateToken(user);

        return MapToUserResponse(user, token);
    }

    public async Task<UserResponse> GetUserByIdAsync(Guid id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
        {
            throw new NotFoundException($"User with ID '{id}' was not found.");
        }

        return MapToUserResponse(user);
    }

    public async Task<IEnumerable<UserResponse>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return users.Select(u => MapToUserResponse(u));
    }

    public async Task<UserResponse> UpdateUserRoleAsync(Guid userId, UserRole newRole)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            throw new NotFoundException($"User with ID '{userId}' was not found.");
        }

        user.Role = newRole;
        await _userRepository.UpdateAsync(user);

        return MapToUserResponse(user);
    }

    private static UserResponse MapToUserResponse(User user, string token = "")
    {
        var response = new UserResponse();
        response.Id = user.Id;
        response.Username = user.Username;
        response.Email = user.Email;
        response.Role = user.Role;
        response.Token = token;
        return response;
    }
}
