using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PharmaSmart.Core.Entities;
using PharmaSmart.Infrastructure;
namespace PharmaSmart.Web;

public class UserStore(PharmaSmartDbContext db) : IUserPasswordStore<User>
{
    public Task<string> GetUserIdAsync(User u, CancellationToken c) => Task.FromResult(u.Id.ToString());
    public Task<string?> GetUserNameAsync(User u, CancellationToken c) => Task.FromResult<string?>(u.Email);
    public Task SetUserNameAsync(User u, string? n, CancellationToken c) { u.Email = n!; return Task.CompletedTask; }
    public Task<string?> GetNormalizedUserNameAsync(User u, CancellationToken c) => Task.FromResult<string?>(u.Email.ToUpperInvariant());
    public Task SetNormalizedUserNameAsync(User u, string? n, CancellationToken c) => Task.CompletedTask;
    public async Task<IdentityResult> CreateAsync(User u, CancellationToken c) { db.Add(u); await db.SaveChangesAsync(c); return IdentityResult.Success; }
    public async Task<IdentityResult> UpdateAsync(User u, CancellationToken c) { db.Update(u); await db.SaveChangesAsync(c); return IdentityResult.Success; }
    public async Task<IdentityResult> DeleteAsync(User u, CancellationToken c) { u.Status = "Inactive"; return await UpdateAsync(u, c); }
    public Task<User?> FindByIdAsync(string id, CancellationToken c)
    { var key = long.Parse(id); return db.Users.FirstOrDefaultAsync(u => u.Id == key && u.Status == "Active", c); }
    public Task<User?> FindByNameAsync(string n, CancellationToken c)
    {
        var normalized = n.Trim();
        return db.Users.FirstOrDefaultAsync(u => u.Status == "Active" && u.Email.ToUpper() == normalized.ToUpper(), c);
    }
    public Task SetPasswordHashAsync(User u, string? h, CancellationToken c) { u.Password = h ?? ""; return Task.CompletedTask; }
    public Task<string?> GetPasswordHashAsync(User u, CancellationToken c) => Task.FromResult<string?>(u.Password);
    public Task<bool> HasPasswordAsync(User u, CancellationToken c) => Task.FromResult(u.Password != "");
    public void Dispose() { }
}

public class ClaimsFactory(UserManager<User> m, IOptions<IdentityOptions> o, PharmaSmartDbContext db) : UserClaimsPrincipalFactory<User>(m, o)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(User user)
    {
        var id = await base.GenerateClaimsAsync(user);
        foreach (var r in await db.UserRoles.Where(x => x.UserId == user.Id).Select(x => x.Role.RoleName).ToListAsync())
            id.AddClaim(new Claim(id.RoleClaimType, r));
        return id;
    }
}
