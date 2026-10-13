using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Common;
using SmartParking.Domain;

namespace SmartParking.Application.Services;

public record TokenResult(string AccessToken, string RefreshToken, DateTime ExpiresAt);

public class AuthService
{
    private readonly IAppDbContext _db;
    private readonly ITokenService _tokens;
    private readonly AuditService _audit;

    public AuthService(IAppDbContext db, ITokenService tokens, AuditService audit)
    {
        _db = db;
        _tokens = tokens;
        _audit = audit;
    }

    public static IReadOnlyList<string> RolesOf(AppUser user) => user.UserRoles.Select(ur => ur.Role.Name).ToList();

    public async Task<Result<AppUser>> RegisterAsync(string fullName, string email, string password, string? phone)
    {
        email = (email ?? "").Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(fullName)) return Result<AppUser>.Fail("Vui lòng nhập họ tên.");
        if (!email.Contains('@')) return Result<AppUser>.Fail("Email không hợp lệ.");
        if ((password ?? "").Length < 6) return Result<AppUser>.Fail("Mật khẩu tối thiểu 6 ký tự.");
        if (await _db.Users.AnyAsync(u => u.Email == email)) return Result<AppUser>.Fail("Email đã được sử dụng.");

        var role = await _db.Roles.FirstAsync(r => r.Name == RoleNames.Customer);
        var user = new AppUser
        {
            FullName = fullName.Trim(),
            Email = email,
            PasswordHash = Passwords.Hash(password!),
            Phone = phone,
            Wallet = new Wallet()
        };
        user.UserRoles.Add(new UserRole { Role = role });

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        await _audit.LogAsync(user.Id, "Register", email);
        return Result<AppUser>.Success(user, "Đăng ký thành công.");
    }

    public async Task<Result<AppUser>> ValidateAsync(string email, string password)
    {
        email = (email ?? "").Trim().ToLowerInvariant();
        var user = await _db.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user == null || !Passwords.Verify(password ?? "", user.PasswordHash))
            return Result<AppUser>.Fail("Email hoặc mật khẩu không đúng.");
        if (!user.IsActive)
            return Result<AppUser>.Fail("Tài khoản đã bị khóa.");

        await _audit.LogAsync(user.Id, "Login", email);
        return Result<AppUser>.Success(user);
    }

    public async Task<TokenResult> IssueTokensAsync(AppUser user)
    {
        var roles = await _db.UserRoles.Where(ur => ur.UserId == user.Id).Select(ur => ur.Role.Name).ToListAsync();
        var (token, expires) = _tokens.CreateAccessToken(user, roles);
        var refresh = new RefreshToken
        {
            UserId = user.Id,
            Token = _tokens.CreateRefreshToken(),
            ExpiresAt = DateTime.Now.AddDays(7)
        };
        _db.RefreshTokens.Add(refresh);
        await _db.SaveChangesAsync();
        return new TokenResult(token, refresh.Token, expires);
    }

    public async Task<Result<TokenResult>> RefreshAsync(string refreshToken)
    {
        var stored = await _db.RefreshTokens.Include(r => r.User).FirstOrDefaultAsync(r => r.Token == refreshToken);
        if (stored == null || !stored.IsActive || !stored.User.IsActive)
            return Result<TokenResult>.Fail("Refresh token không hợp lệ hoặc đã hết hạn.");

        stored.RevokedAt = DateTime.Now;
        var tokens = await IssueTokensAsync(stored.User);
        return Result<TokenResult>.Success(tokens);
    }

    public async Task<Result> UpdateProfileAsync(int userId, string fullName, string? phone)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return Result.Fail("Không tìm thấy người dùng.");
        if (string.IsNullOrWhiteSpace(fullName)) return Result.Fail("Họ tên không được để trống.");
        user.FullName = fullName.Trim();
        user.Phone = phone;
        await _db.SaveChangesAsync();
        await _audit.LogAsync(userId, "UpdateProfile");
        return Result.Success("Đã cập nhật thông tin.");
    }

    public async Task<Result> ChangePasswordAsync(int userId, string oldPassword, string newPassword)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return Result.Fail("Không tìm thấy người dùng.");
        if (!Passwords.Verify(oldPassword ?? "", user.PasswordHash)) return Result.Fail("Mật khẩu hiện tại không đúng.");
        if ((newPassword ?? "").Length < 6) return Result.Fail("Mật khẩu mới tối thiểu 6 ký tự.");
        user.PasswordHash = Passwords.Hash(newPassword!);
        await _db.SaveChangesAsync();
        await _audit.LogAsync(userId, "ChangePassword");
        return Result.Success("Đã đổi mật khẩu.");
    }

    public async Task<Result> SetRoleAsync(int actorId, int userId, string roleName)
    {
        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
        if (role == null) return Result.Fail("Vai trò không tồn tại.");

        var existing = await _db.UserRoles.Where(ur => ur.UserId == userId).ToListAsync();
        _db.UserRoles.RemoveRange(existing);
        _db.UserRoles.Add(new UserRole { UserId = userId, RoleId = role.Id });
        await _db.SaveChangesAsync();
        await _audit.LogAsync(actorId, "SetRole", $"user {userId} -> {roleName}");
        return Result.Success("Đã cập nhật vai trò.");
    }

    public async Task<Result> SetActiveAsync(int actorId, int userId, bool active)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return Result.Fail("Không tìm thấy người dùng.");
        user.IsActive = active;
        await _db.SaveChangesAsync();
        await _audit.LogAsync(actorId, active ? "UnlockUser" : "LockUser", user.Email);
        return Result.Success(active ? "Đã mở khóa tài khoản." : "Đã khóa tài khoản.");
    }
}
