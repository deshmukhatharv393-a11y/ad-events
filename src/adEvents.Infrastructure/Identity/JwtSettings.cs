namespace adEvents.Infrastructure.Identity;

public record JwtSettings(string Issuer, string Audience, string Key, int ExpiryMinutes);
