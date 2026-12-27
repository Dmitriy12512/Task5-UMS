using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using UMS.Data;
using UMS.Models;
using UMS.ViewModels;

namespace UMS.Services;

public class UserService(AppDbContext context)
{
    private readonly AppDbContext _context = context;

    public async Task<bool> RegisterAsync(RegisterViewModel model, string verificationToken, CancellationToken cancellationToken = default)
    {
        var user = new User
        {
            Name = model.Name.Trim(),
            Position = model.Position?.Trim(),
            Email = model.Email.Trim().ToLowerInvariant(),
            PHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
            Status = Status.Unverified,
            EVToken = HashToken(verificationToken)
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

    public async Task<bool> VerifyEmailAsync( string token, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(token))
            return false;

        var tokenHash = HashToken(token);
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.EVToken == tokenHash, cancellationToken);

        if (user is null)
            return false;

        if (user.Status == Status.Blocked)
        {
            return false;
        }

        if (user.Status == Status.Unverified)
        {
            user.Status = Status.Active;
        }

        user.EVToken = null;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static string HashToken(string token)
    {
        var hash = SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hash);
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

    public async Task<List<User>> GetUsersAsync (string? sort, string? sortDir, string? filter, CancellationToken cancellationToken = default)
    {
        var query = _context.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim().ToLowerInvariant();
            query = query.Where(u => 
            u.Name.ToLower().Contains(f) || u.Email.ToLower().Contains(f));
        }

        var isAcs = string.Equals(sortDir, "asc");

        query = (sort?.ToLowerInvariant()) switch
        {
            "name" => isAcs ? query.OrderBy(u => u.Name) : query.OrderByDescending(u => u.Name),
            "email" => isAcs ? query.OrderBy(u => u.Email) : query.OrderByDescending(u => u.Email),
            "status" => isAcs ? query.OrderBy(u => u.Status) : query.OrderByDescending(u => u.Status),
            _ => isAcs ? query.OrderBy(u => u.LastLogin.HasValue).ThenBy(u => u.LastLogin) 
                : query.OrderByDescending(u => u.LastLogin.HasValue).ThenByDescending(u => u.LastLogin)
        };

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<int> BlockUserAsync(int[] uId, CancellationToken cancellationToken = default)
    {
        if (uId.Length == 0) return 0;

        return await _context.Users
            .Where(u => uId.Contains(u.Id))
            .ExecuteUpdateAsync(
                set => set.SetProperty(u => u.Status, Status.Blocked),
                cancellationToken);
    }

    public async Task<int> UnblockUserAsync(int[] uId, CancellationToken cancellationToken = default)
    {
        if (uId.Length == 0) return 0;

        return await _context.Users
            .Where(u => uId.Contains(u.Id))
            .ExecuteUpdateAsync(
                set => set.SetProperty(u => u.Status, Status.Active),
                cancellationToken);
    }

    public async Task<int> DeleteUsers (int[] uId, CancellationToken cancellationToken = default)
    {
        if (uId.Length == 0) return 0;

        return await _context.Users
            .Where(u => uId.Contains(u.Id))
            .ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<int> DeleteUnverified (CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Where(u => u.Status == Status.Unverified)
            .ExecuteDeleteAsync(cancellationToken);
    }
}