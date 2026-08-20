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
    //asNoTracking() is used to improve performance when you don't need to track changes
    //to the entities being queried. It tells Entity Framework not to keep track of the entities in the context,
    //which can reduce memory usage and improve query performance.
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

    //ienumerable is used to represent a collection of objects that can be enumerated,
    //meaning you can iterate over the collection using a foreach loop or LINQ queries.
    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users.AsNoTracking().OrderByDescending(u => u.CreatedAt).ToListAsync();
    }

    public async Task<bool> ExistsByUsernameAsync(string username)
    {
        string lowerUsername = username.ToLower();
        return await _context.Users.AnyAsync(u => u.Username.ToLower() == lowerUsername);
    }
    //AnyAsync is used to check if any records in the Users table match the given condition (username or email).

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
    //saveChangesAsync is used to persist the changes made to the context (adding a new user) to the database.

    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }
}
