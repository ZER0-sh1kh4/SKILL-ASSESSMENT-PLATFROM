using Identity.Application.Interfaces;
using Identity.Domain.Entities;
using Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IdentityDbContext _context;

    public UserRepository(IdentityDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        string lowerUsername = username.Trim().ToLower();
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username.ToLower() == lowerUsername);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        string lowerEmail = email.Trim().ToLower();
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email.ToLower() == lowerEmail);
    }

    public async Task<User?> GetByUsernameOrEmailAsync(string usernameOrEmail)
    {
        string identifier = usernameOrEmail.Trim().ToLower();
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(
            u => u.Username.ToLower() == identifier || u.Email.ToLower() == identifier
        );
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users.AsNoTracking().OrderByDescending(u => u.CreatedAt).ToListAsync();
    }

    public async Task<bool> ExistsByUsernameAsync(string username)
    {
        string lowerUsername = username.ToLower();
        return await _context.Users.AnyAsync(u => u.Username.ToLower() == lowerUsername);
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        string lowerEmail = email.ToLower();
        return await _context.Users.AnyAsync(u => u.Email.ToLower() == lowerEmail);
    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }
}
