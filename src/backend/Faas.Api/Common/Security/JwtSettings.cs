namespace Faas.Api.Common.Security;

/// <summary>
/// JWT configuration settings for authentication.
/// </summary>
public sealed class JwtSettings
{
    public string Issuer { get; init; } = "Faas";
    public string Audience { get; init; } = "Faas";
    public string SecretKey { get; init; } = "DefaultSecretKey_MustBeAtLeast32Characters!";
    public int ExpirationMinutes { get; init; } = 60;
}
