namespace PeppolSMP.Lookup.Identifiers;

/// <summary>
/// Simple implementation of IDocumentTypeIdentifier.
/// Port of com.helger.peppolid.simple.doctype.SimpleDocumentTypeIdentifier from peppol-commons.
/// </summary>
public sealed class SimpleDocumentTypeIdentifier : IDocumentTypeIdentifier, IEquatable<SimpleDocumentTypeIdentifier>
{
    /// <summary>
    /// The default Peppol document type identifier scheme
    /// </summary>
    public const string DefaultScheme = "busdox-docid-qns";

    /// <summary>
    /// The Peppol wildcard document type scheme (for wildcard registrations)
    /// </summary>
    public const string WildcardScheme = "peppol-doctype-wildcard";

    public string Scheme { get; }
    public string Value { get; }

    public SimpleDocumentTypeIdentifier(string scheme, string value)
    {
        Scheme = scheme ?? throw new ArgumentNullException(nameof(scheme));
        Value = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Creates a document type identifier with the default scheme
    /// </summary>
    public static SimpleDocumentTypeIdentifier CreateWithDefaultScheme(string value)
        => new(DefaultScheme, value);

    /// <summary>
    /// Parses a URI-encoded document type identifier
    /// </summary>
    public static SimpleDocumentTypeIdentifier Parse(string uriEncoded)
    {
        if (string.IsNullOrWhiteSpace(uriEncoded))
            throw new ArgumentException("Document type identifier cannot be null or empty", nameof(uriEncoded));

        var decoded = Uri.UnescapeDataString(uriEncoded);
        var separatorIndex = decoded.IndexOf("::", StringComparison.Ordinal);

        if (separatorIndex < 0)
            throw new FormatException($"Invalid document type identifier format: {uriEncoded}. Expected format: scheme::value");

        var scheme = decoded[..separatorIndex];
        var value = decoded[(separatorIndex + 2)..];

        return new SimpleDocumentTypeIdentifier(scheme, value);
    }

    /// <summary>
    /// Tries to parse a URI-encoded document type identifier
    /// </summary>
    public static bool TryParse(string uriEncoded, out SimpleDocumentTypeIdentifier? result)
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

    public bool Equals(SimpleDocumentTypeIdentifier? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return string.Equals(Scheme, other.Scheme, StringComparison.OrdinalIgnoreCase) &&
               string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);
    }

    public override bool Equals(object? obj) => obj is SimpleDocumentTypeIdentifier other && Equals(other);

    public override int GetHashCode() =>
        HashCode.Combine(Scheme.ToLowerInvariant(), Value.ToLowerInvariant());

    public static bool operator ==(SimpleDocumentTypeIdentifier? left, SimpleDocumentTypeIdentifier? right)
        => Equals(left, right);

    public static bool operator !=(SimpleDocumentTypeIdentifier? left, SimpleDocumentTypeIdentifier? right)
        => !Equals(left, right);
}
