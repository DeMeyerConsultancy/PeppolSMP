namespace PeppolSMP.Core.Domain.Identifiers;

/// <summary>
/// Represents a participant identifier in the Peppol network.
/// A participant is identified by a scheme and a value (e.g., iso6523-actorid-upis::0088:1234567890123)
/// </summary>
public sealed class ParticipantIdentifier : IEquatable<ParticipantIdentifier>
{
    /// <summary>
    /// The default Peppol participant identifier scheme
    /// </summary>
    public const string DefaultScheme = "iso6523-actorid-upis";

    /// <summary>
    /// The identifier scheme (e.g., "iso6523-actorid-upis")
    /// </summary>
    public string Scheme { get; }

    /// <summary>
    /// The identifier value (e.g., "0088:1234567890123")
    /// </summary>
    public string Value { get; }

    public ParticipantIdentifier(string scheme, string value)
    {
        Scheme = scheme?.ToLowerInvariant() ?? throw new ArgumentNullException(nameof(scheme));
        Value = value?.ToLowerInvariant() ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Creates a participant identifier using the default Peppol scheme
    /// </summary>
    public static ParticipantIdentifier CreateWithDefaultScheme(string value)
        => new(DefaultScheme, value);

    /// <summary>
    /// Parses a URI-encoded participant identifier (e.g., "iso6523-actorid-upis::0088:1234567890123")
    /// </summary>
    public static ParticipantIdentifier Parse(string uriEncoded)
    {
        if (string.IsNullOrWhiteSpace(uriEncoded))
            throw new ArgumentException("Participant identifier cannot be null or empty", nameof(uriEncoded));

        var decoded = Uri.UnescapeDataString(uriEncoded);
        var separatorIndex = decoded.IndexOf("::", StringComparison.Ordinal);

        if (separatorIndex < 0)
            throw new FormatException($"Invalid participant identifier format: {uriEncoded}. Expected format: scheme::value");

        var scheme = decoded[..separatorIndex];
        var value = decoded[(separatorIndex + 2)..];

        return new ParticipantIdentifier(scheme, value);
    }

    /// <summary>
    /// Returns the URI-encoded representation of this identifier
    /// </summary>
    public string ToUriEncoded()
        => Uri.EscapeDataString($"{Scheme}::{Value}");

    /// <summary>
    /// Returns the standard string representation (scheme::value)
    /// </summary>
    public override string ToString()
        => $"{Scheme}::{Value}";

    public bool Equals(ParticipantIdentifier? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Scheme == other.Scheme && Value == other.Value;
    }

    public override bool Equals(object? obj)
        => obj is ParticipantIdentifier other && Equals(other);

    public override int GetHashCode()
        => HashCode.Combine(Scheme, Value);

    public static bool operator ==(ParticipantIdentifier? left, ParticipantIdentifier? right)
        => Equals(left, right);

    public static bool operator !=(ParticipantIdentifier? left, ParticipantIdentifier? right)
        => !Equals(left, right);
}
