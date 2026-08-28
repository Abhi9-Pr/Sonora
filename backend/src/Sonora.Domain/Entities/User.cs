using Sonora.Domain.ValueObjects;

namespace Sonora.Domain.Entities;

public sealed class User
{
    private User(
        Guid id,
        string email,
        string passwordHash,
        string displayName,
        UserPreferences preferences,
        DateTimeOffset createdAt)
    {
        Id = id;
        Email = email;
        PasswordHash = passwordHash;
        DisplayName = displayName;
        Preferences = preferences;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public string DisplayName { get; private set; }
    public UserPreferences Preferences { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static User Create(
        string email,
        string passwordHash,
        string displayName,
        UserPreferences? preferences = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);

        return new User(
            Guid.NewGuid(),
            email.Trim().ToLowerInvariant(),
            passwordHash,
            displayName.Trim(),
            preferences ?? UserPreferences.Default(),
            DateTimeOffset.UtcNow);
    }

    public void UpdatePreferences(UserPreferences preferences)
    {
        ArgumentNullException.ThrowIfNull(preferences);
        Preferences = preferences;
    }
}
