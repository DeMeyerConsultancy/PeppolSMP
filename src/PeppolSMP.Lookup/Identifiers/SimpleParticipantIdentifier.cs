namespace PeppolSMP.Lookup.Identifiers;

/// <summary>
/// Simple implementation of IParticipantIdentifier.
/// Port of com.helger.peppolid.simple.participant.SimpleParticipantIdentifier from peppol-commons.
/// </summary>
public sealed class SimpleParticipantIdentifier : IParticipantIdentifier, IEquatable<SimpleParticipantIdentifier>
{
    /// <summary>
    /// The default Peppol participant identifier scheme
    /// </summary>
    public const string DefaultScheme = "iso6523-actorid-upis";

    public string Scheme { get; }
    public string Value { get; }

    public SimpleParticipantIdentifier(string scheme, string value)
    {
        Scheme = scheme ?? throw new ArgumentNullException(nameof(scheme));
        Value = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Creates a participant identifier with the default Peppol scheme
    /// </summary>
    public static SimpleParticipantIdentifier CreateWithDefaultScheme(string value)
        => new(DefaultScheme, value);

    /// <summary>
    /// Parses a URI-encoded participant identifier (e.g., "iso6523-actorid-upis::0088:1234567890123")
    /// </summary>
    public static SimpleParticipantIdentifier Parse(string uriEncoded)
    {
        if (string.IsNullOrWhiteSpace(uriEncoded))
            throw new ArgumentException("Participant identifier cannot be null or empty", nameof(uriEncoded));

        var decoded = Uri.UnescapeDataString(uriEncoded);
        var separatorIndex = decoded.IndexOf("::", StringComparison.Ordinal);

        if (separatorIndex < 0)
            throw new FormatException($"Invalid participant identifier format: {uriEncoded}. Expected format: scheme::value");

        var scheme = decoded[..separatorIndex];
        var value = decoded[(separatorIndex + 2)..];

        return new SimpleParticipantIdentifier(scheme, value);
    }

    /// <summary>
    /// Tries to parse a URI-encoded participant identifier
    /// </summary>
    public static bool TryParse(string uriEncoded, out SimpleParticipantIdentifier? result)
    {
        try
        {
            result = Parse(uriEncoded);
            return true;
        }
        catch
        {
            result = null;
            return false;
        }
    }

    public override string ToString() => ((IIdentifier)this).GetURIEncoded();

    public bool Equals(SimpleParticipantIdentifier? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return string.Equals(Scheme, other.Scheme, StringComparison.OrdinalIgnoreCase) &&
               string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);
    }

    public override bool Equals(object? obj) => obj is SimpleParticipantIdentifier other && Equals(other);

    public override int GetHashCode() =>
        HashCode.Combine(Scheme.ToLowerInvariant(), Value.ToLowerInvariant());

    public static bool operator ==(SimpleParticipantIdentifier? left, SimpleParticipantIdentifier? right)
        => Equals(left, right);

    public static bool operator !=(SimpleParticipantIdentifier? left, SimpleParticipantIdentifier? right)
        => !Equals(left, right);
}
