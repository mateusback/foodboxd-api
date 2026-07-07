using Foodboxd.Application.Common.Exceptions;
using Foodboxd.Application.Common.Interfaces;
using Foodboxd.Application.Identity;
using Foodboxd.Application.Identity.Dtos;
using Foodboxd.Application.Lists;
using Foodboxd.Domain.Entities;
using Foodboxd.Domain.Enums;
using Foodboxd.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Foodboxd.Infrastructure.Identity;

public class IdentityService(
    UserManager<ApplicationUser> userManager,
    AppDbContext db,
    IJwtTokenService jwtTokenService) : IIdentityService
{
    public async Task<AuthResponseDto> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var username = request.Username.ToLowerInvariant();

        if (await db.UserProfiles.AnyAsync(p => p.Username == username, cancellationToken))
            throw new ConflictException("Username is already taken.");

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            UserName = request.Email,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            throw new AppException(string.Join("; ", result.Errors.Select(e => e.Description)), "registration_failed");

        var now = DateTimeOffset.UtcNow;
        var profile = new UserProfile
        {
            UserId = user.Id,
            Username = username,
            DisplayName = request.DisplayName.Trim(),
            CreatedAt = now,
            UpdatedAt = now
        };
        db.UserProfiles.Add(profile);

        var eatlistNow = DateTimeOffset.UtcNow;
        db.UserLists.Add(new UserList
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Name = EatlistDefaults.Name,
            Description = EatlistDefaults.Description,
            Visibility = Visibility.Private,
            IsEatlist = true,
            CreatedAt = eatlistNow,
            UpdatedAt = eatlistNow
        });

        await db.SaveChangesAsync(cancellationToken);

        var token = jwtTokenService.GenerateToken(user.Id, user.Email!, username);
        return new AuthResponseDto(token, UserMeMapper.ToDto(profile, user.Email!));
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(request.Email)
            ?? throw new UnauthorizedException("Invalid email or password.");

        if (!await userManager.CheckPasswordAsync(user, request.Password))
            throw new UnauthorizedException("Invalid email or password.");

        var profile = await db.UserProfiles.AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == user.Id, cancellationToken)
            ?? throw new NotFoundException("Profile not found.");

        var token = jwtTokenService.GenerateToken(user.Id, user.Email!, profile.Username);
        return new AuthResponseDto(
            token,
            UserMeMapper.ToDto(profile, user.Email!));
    }

    public async Task<UserMeDto> GetUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString())
            ?? throw new NotFoundException("User not found.");

        var profile = await db.UserProfiles.AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken)
            ?? throw new NotFoundException("Profile not found.");

        return UserMeMapper.ToDto(profile, user.Email!);
    }
}
