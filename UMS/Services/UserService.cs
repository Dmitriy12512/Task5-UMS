using Microsoft.EntityFrameworkCore;
using UMS.Data;
using UMS.Models;
using UMS.ViewModels;

namespace UMS.Services;

public class UserService(AppDbContext context)
{
    private readonly AppDbContext _context = context;

    public async Task<bool> RegisterAsync(RegisterViewModel model, CancellationToken cancellationToken = default)
    {
        var email = model.Email.Trim().ToLowerInvariant();


        var user = new User
        {
            Name = model.Name.Trim(),
            Position = model.Position?.Trim(),
            Email = email,
            PHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
            Status = Status.Unverified
        };

        _context.Users.Add(user);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException { SqlState: "23505" })
        {
            return false;
        }
    }

    public async Task<User?> LoginAsync (LoginViewModel model, CancellationToken cancellationToken = default)
    {
        var email = model.Email.Trim().ToLowerInvariant();
        var user = await _context.Users.FirstOrDefaultAsync (
            candidate => candidate.Email == email, 
            cancellationToken);
        
        if (user is null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PHash))
        {
            return null;
        }
        if (user.Status == Status.Blocked)
        {
            return null;
        }

        user.LastLogin = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        return user;
    }
}