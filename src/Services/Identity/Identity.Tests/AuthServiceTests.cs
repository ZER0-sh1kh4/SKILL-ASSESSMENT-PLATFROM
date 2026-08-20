using Identity.Application.DTOs;
using Identity.Application.Interfaces;
using Identity.Application.Services;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Moq;
using Common.Exceptions;
using Xunit;

namespace Identity.Tests;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepoMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _userRepoMock = new Mock<IUserRepository>();
        _tokenServiceMock = new Mock<ITokenService>();
        _passwordHasherMock = new Mock<IPasswordHasher>();

        _authService = new AuthService(
            _userRepoMock.Object,
            _tokenServiceMock.Object,
            _passwordHasherMock.Object
        );
    }

    [Fact]
    public async Task RegisterAsync_ShouldReturnUserResponse_WhenValidRequest()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Username = "johndoe",
            Email = "john@example.com",
            Password = "Password123"
        };

        _userRepoMock.Setup(r => r.ExistsByUsernameAsync(request.Username)).ReturnsAsync(false);
        _userRepoMock.Setup(r => r.ExistsByEmailAsync(request.Email)).ReturnsAsync(false);
        _passwordHasherMock.Setup(p => p.HashPassword(request.Password)).Returns("hashed_pwd");
        _tokenServiceMock.Setup(t => t.GenerateToken(It.IsAny<User>())).Returns("jwt_token_123");

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("johndoe", result.Username);
        Assert.Equal("john@example.com", result.Email);
        Assert.Equal("jwt_token_123", result.Token);
        _userRepoMock.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_ShouldThrowBadRequestException_WhenUsernameAlreadyExists()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Username = "johndoe",
            Email = "john@example.com",
            Password = "Password123"
        };

        _userRepoMock.Setup(r => r.ExistsByUsernameAsync(request.Username)).ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(() => _authService.RegisterAsync(request));
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnToken_WhenCredentialsAreValid()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "johndoe",
            Email = "john@example.com",
            PasswordHash = "hashed_pwd",
            Role = UserRole.Candidate
        };

        var loginRequest = new LoginRequest
        {
            UsernameOrEmail = "johndoe",
            Password = "Password123"
        };

        _userRepoMock.Setup(r => r.GetByUsernameOrEmailAsync(loginRequest.UsernameOrEmail)).ReturnsAsync(user);
        _passwordHasherMock.Setup(p => p.VerifyPassword("Password123", "hashed_pwd")).Returns(true);
        _tokenServiceMock.Setup(t => t.GenerateToken(user)).Returns("jwt_token_123");

        // Act
        var result = await _authService.LoginAsync(loginRequest);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("jwt_token_123", result.Token);
    }

    [Fact]
    public async Task LoginAsync_ShouldThrowUnauthorizedException_WhenPasswordIsInvalid()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "johndoe",
            Email = "john@example.com",
            PasswordHash = "hashed_pwd"
        };

        var loginRequest = new LoginRequest
        {
            UsernameOrEmail = "johndoe",
            Password = "WrongPassword"
        };

        _userRepoMock.Setup(r => r.GetByUsernameOrEmailAsync(loginRequest.UsernameOrEmail)).ReturnsAsync(user);
        _passwordHasherMock.Setup(p => p.VerifyPassword("WrongPassword", "hashed_pwd")).Returns(false);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedException>(() => _authService.LoginAsync(loginRequest));
    }

    [Fact]
    public async Task GetAllUsersAsync_ShouldReturnAllUsers()
    {
        // Arrange
        var users = new List<User>
        {
            new() { Id = Guid.NewGuid(), Username = "user1", Email = "user1@example.com", Role = UserRole.Candidate },
            new() { Id = Guid.NewGuid(), Username = "user2", Email = "user2@example.com", Role = UserRole.Admin }
        };
        _userRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(users);

        // Act
        var result = await _authService.GetAllUsersAsync();

        // Assert
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task UpdateUserRoleAsync_ShouldUpdateRole_WhenUserExists()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Username = "candidate1",
            Email = "candidate1@example.com",
            Role = UserRole.Candidate
        };
        _userRepoMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);

        // Act
        var result = await _authService.UpdateUserRoleAsync(userId, UserRole.Admin);

        // Assert
        Assert.Equal(UserRole.Admin, result.Role);
        _userRepoMock.Verify(r => r.UpdateAsync(user), Times.Once);
    }
}
