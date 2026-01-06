namespace PeppolSMP.Lookup.Identifiers;

/// <summary>
/// Simple implementation of IProcessIdentifier.
/// Port of com.helger.peppolid.simple.process.SimpleProcessIdentifier from peppol-commons.
/// </summary>
public sealed class SimpleProcessIdentifier : IProcessIdentifier, IEquatable<SimpleProcessIdentifier>
{
    /// <summary>
    /// The default Peppol process identifier scheme
    /// </summary>
    public const string DefaultScheme = "cenbii-procid-ubl";

    public string Scheme { get; }
    public string Value { get; }

    public SimpleProcessIdentifier(string scheme, string value)
    {
        Scheme = scheme ?? throw new ArgumentNullException(nameof(scheme));
        Value = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Creates a process identifier with the default scheme
    /// </summary>
    public static SimpleProcessIdentifier CreateWithDefaultScheme(string value)
        => new(DefaultScheme, value);

    /// <summary>
    /// Parses a URI-encoded process identifier
    /// </summary>
    public static SimpleProcessIdentifier Parse(string uriEncoded)
    {
        if (string.IsNullOrWhiteSpace(uriEncoded))
            throw new ArgumentException("Process identifier cannot be null or empty", nameof(uriEncoded));

        var decoded = Uri.UnescapeDataString(uriEncoded);
        var separatorIndex = decoded.IndexOf("::", StringComparison.Ordinal);

        if (separatorIndex < 0)
            throw new FormatException($"Invalid process identifier format: {uriEncoded}. Expected format: scheme::value");

        var scheme = decoded[..separatorIndex];
        var value = decoded[(separatorIndex + 2)..];

        return new SimpleProcessIdentifier(scheme, value);
    }

    /// <summary>
    /// Tries to parse a URI-encoded process identifier
    /// </summary>
    public static bool TryParse(string uriEncoded, out SimpleProcessIdentifier? result)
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

    public bool Equals(SimpleProcessIdentifier? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return string.Equals(Scheme, other.Scheme, StringComparison.OrdinalIgnoreCase) &&
               string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);
    }

    public override bool Equals(object? obj) => obj is SimpleProcessIdentifier other && Equals(other);

    public override int GetHashCode() =>
        HashCode.Combine(Scheme.ToLowerInvariant(), Value.ToLowerInvariant());

    public static bool operator ==(SimpleProcessIdentifier? left, SimpleProcessIdentifier? right)
        => Equals(left, right);

    public static bool operator !=(SimpleProcessIdentifier? left, SimpleProcessIdentifier? right)
        => !Equals(left, right);
}
