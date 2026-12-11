using Application.Common.Results;
using Application.Interfaces;
using Application.Interfaces.Queries;
using Application.Localization;
using Domain.Entities;
using Domain.Interfaces;
using PortalPanel.Application.Requests.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;

namespace Application.Services;
public class AuthService(
    IJwtTokenGenerator jwtTokenGenerator,
    IUserAuthQueries userAuthQueries,
    IUserAuthQueries userRepo,
    ITenantProvisioner tenantProvisioner,
    ICommonCommands<AccessAndRefreshToken> tokenRepo,
    IConfiguration _config,
    IStringLocalizer localizer) : IScopedService , IAuthService
{
    public async Task<Result<AuthResponseDto>> LoginAsync(LoginRequestDto request, string? apiKey, string deviceType, CancellationToken ct)
    {
        if (!TryParseDeviceType(deviceType, out var parsedDeviceType))
            return Error.BadRequest(localizer[MessageKeys.Auth.UnsupportedDeviceType]);

        var user = await userAuthQueries.GetByEmailWithRoleAsync(request.Email, ct);
        if (user is null || !user.VerifyPassword(request.Password))
            return Error.Validation(localizer[MessageKeys.Auth.InvalidCredentials]);

        if (ValidateMobileApiKey(parsedDeviceType, apiKey) is { } apiKeyError)
            return apiKeyError;

        await RevokeOldDeviceTokenAsync(user.Id, parsedDeviceType, ct);

        var token = jwtTokenGenerator.GenerateToken(user);
        var refreshToken = Guid.NewGuid().ToString("N");
        var (tokenExpiry, refreshTokenExpiry) = GetExpiryWindows(parsedDeviceType);

        var tokenRegistration = new AccessAndRefreshToken(user.Id, user.TenantId, parsedDeviceType, token, refreshToken, tokenExpiry, refreshTokenExpiry);
        await tokenRepo.SaveMeAsync(tokenRegistration, ct);

        return AuthResponseDto.Success(token, refreshToken, user, localizer[MessageKeys.Auth.LoginSuccess]);
    }

    public async Task<Result<AuthResponseDto>> RegisterAsync(RegisterRequestDto request, CancellationToken ct = default)
    {
        var existingUser = await userRepo.FindThisAsync(u => u.Email == request.Email || u.Username == request.Username || u.PhoneNumber == request.PhoneNumber, ct);
        if (existingUser is not null)
        {
            if (string.Equals(existingUser.Email, request.Email, StringComparison.OrdinalIgnoreCase))
                return Error.Conflict(localizer[MessageKeys.Auth.EmailInUse], nameof(request.Email));

            if (string.Equals(existingUser.Username, request.Username, StringComparison.OrdinalIgnoreCase))
                return Error.Conflict(localizer[MessageKeys.Auth.UsernameInUse], nameof(request.Username));

            if (existingUser.PhoneNumber == request.PhoneNumber)
                return Error.Conflict(localizer[MessageKeys.Auth.PhoneNumberInUse], nameof(request.PhoneNumber));
        }

        // Every registration starts a new tenant (company / individual / office account) whose first user is its owner.
        // The validator has already checked that AccountType is one of the enum names.
        var accountType = Enum.Parse<AccountType>(request.AccountType, ignoreCase: true);
        var newUser = new User(Guid.NewGuid(), null, request.Username, request.Email, true, request.PhoneNumber);
        newUser.Password = new PasswordHasher<User>().HashPassword(newUser, request.Password);

        // Saves the owner in the new tenant and gives them the shared owner role for that account type
        // (COMPANY_OWNER, INDIVIDUAL_OWNER or OFFICE_OWNER). No role is created per tenant.
        await tenantProvisioner.CreateTenantAsync(newUser, accountType, ct);
        return AuthResponseDto.MessageOnly(localizer[MessageKeys.Auth.RegisterSuccess]);
    }

    public async Task<Result<AuthResponseDto>> LogoutAsync(Guid userId, string? apiKey, string deviceType, CancellationToken ct)
    {
        if (!TryParseDeviceType(deviceType, out var parsedDeviceType))
            return Error.BadRequest(localizer[MessageKeys.Auth.UnsupportedDeviceType]);

        if (ValidateMobileApiKey(parsedDeviceType, apiKey) is { } apiKeyError)
            return apiKeyError;

        await RevokeOldDeviceTokenAsync(userId, parsedDeviceType, ct);
        return AuthResponseDto.MessageOnly(localizer[MessageKeys.Auth.LogoutSuccess]);
    }

    public async Task<Result<AuthResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request, string? apiKey, string deviceType, CancellationToken ct)
    {
        if (!TryParseDeviceType(deviceType, out var parsedDeviceType))
            return Error.BadRequest(localizer[MessageKeys.Auth.UnsupportedDeviceType]);

        if (ValidateMobileApiKey(parsedDeviceType, apiKey) is { } apiKeyError)
            return apiKeyError;

        var storedToken = await userRepo.GetStoredToken(
            t => t.RefreshToken == request.RefreshToken && t.DeviceType == parsedDeviceType,
            ct);

        if (storedToken is null || storedToken.IsRevoked || storedToken.IsExpired)
            return Error.Unauthorized(localizer[MessageKeys.Auth.InvalidRefreshToken]);

        var user = await userAuthQueries.GetByIdWithRoleAsync(storedToken.UserId, ct);
        if (user is null)
            return Error.Unauthorized(localizer[MessageKeys.Auth.UserNotFound]);

        await tokenRepo.DeleteThisAsync(t => t.Id == storedToken.Id, ct);

        var newAccessToken = jwtTokenGenerator.GenerateToken(user);
        var newRefreshToken = Guid.NewGuid().ToString("N");
        var (tokenExpiry, refreshTokenExpiry) = GetExpiryWindows(parsedDeviceType);

        var newTokenEntity = new AccessAndRefreshToken(
            user.Id,
            user.TenantId,
            parsedDeviceType,
            newAccessToken,
            newRefreshToken,
            tokenExpiry,
            refreshTokenExpiry);

        await tokenRepo.SaveMeAsync(newTokenEntity, ct);
        return AuthResponseDto.Success(newAccessToken, newRefreshToken, user);
    }

    private static bool TryParseDeviceType(string deviceType, out DeviceType parsedDeviceType)
        => Enum.TryParse(deviceType, true, out parsedDeviceType) && Enum.IsDefined(parsedDeviceType);

    /// <summary>Mobile clients must send the configured API key. Returns the error, or null when the key is fine.</summary>
    private Error? ValidateMobileApiKey(DeviceType deviceType, string? apiKey)
    {
        if (deviceType != DeviceType.MOBILE)
            return null;

        var validKey = _config["ApiSettings:MobileApiKey"];
        return string.IsNullOrEmpty(apiKey) || apiKey != validKey
            ? Error.Unauthorized(localizer[MessageKeys.Auth.InvalidMobileApiKey])
            : null;
    }

    private Task RevokeOldDeviceTokenAsync(Guid userId, DeviceType deviceType, CancellationToken ct)
        => tokenRepo.DeleteThisAsync(t => t.UserId == userId && t.DeviceType == deviceType, ct);

    private static (DateTime TokenExpiry, DateTime RefreshTokenExpiry) GetExpiryWindows(DeviceType deviceType)
    {
        var isMobile = deviceType == DeviceType.MOBILE;
        var tokenExpiry = isMobile ? DateTime.UtcNow.AddDays(30) : DateTime.UtcNow.AddHours(24);
        var refreshTokenExpiry = isMobile ? DateTime.UtcNow.AddDays(35) : DateTime.UtcNow.AddDays(7);
        return (tokenExpiry, refreshTokenExpiry);
    }
}

public static class AuthServiceExtensions
{
    public static bool VerifyPassword(this User user, string password)
    {
        // Hashes created by older Identity versions verify as SuccessRehashNeeded; still a valid password.
        return new PasswordHasher<User>().VerifyHashedPassword(user, user.Password, password)
                is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
