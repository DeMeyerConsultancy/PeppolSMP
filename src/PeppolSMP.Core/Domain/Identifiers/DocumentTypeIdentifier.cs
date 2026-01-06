namespace PeppolSMP.Core.Domain.Identifiers;

/// <summary>
/// Represents a document type identifier in the Peppol network.
/// Identifies the type of business document (e.g., Invoice, Order, etc.)
/// </summary>
public sealed class DocumentTypeIdentifier : IEquatable<DocumentTypeIdentifier>
{
    /// <summary>
    /// The default Peppol document type identifier scheme
    /// </summary>
    public const string DefaultScheme = "busdox-docid-qns";

    /// <summary>
    /// The identifier scheme
    /// </summary>
    public string Scheme { get; }

    /// <summary>
    /// The identifier value (e.g., "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2::Invoice##...")
    /// </summary>
    public string Value { get; }

    public DocumentTypeIdentifier(string scheme, string value)
    {
        Scheme = scheme ?? throw new ArgumentNullException(nameof(scheme));
        Value = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Creates a document type identifier using the default scheme
    /// </summary>
    public static DocumentTypeIdentifier CreateWithDefaultScheme(string value)
        => new(DefaultScheme, value);

    /// <summary>
    /// Parses a URI-encoded document type identifier
    /// </summary>
    public static DocumentTypeIdentifier Parse(string uriEncoded)
    {
        if (string.IsNullOrWhiteSpace(uriEncoded))
            throw new ArgumentException("Document type identifier cannot be null or empty", nameof(uriEncoded));

        var decoded = Uri.UnescapeDataString(uriEncoded);
        var separatorIndex = decoded.IndexOf("::", StringComparison.Ordinal);

        if (separatorIndex < 0)
            throw new FormatException($"Invalid document type identifier format: {uriEncoded}. Expected format: scheme::value");

        var scheme = decoded[..separatorIndex];
        var value = decoded[(separatorIndex + 2)..];

        return new DocumentTypeIdentifier(scheme, value);
    }

    /// <summary>
    /// Returns the URI-encoded representation of this identifier
    /// </summary>
    public string ToUriEncoded()
        => Uri.EscapeDataString($"{Scheme}::{Value}");

    public override string ToString()
        => $"{Scheme}::{Value}";

    public bool Equals(DocumentTypeIdentifier? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Scheme == other.Scheme && Value == other.Value;
    }

    public override bool Equals(object? obj)
        => obj is DocumentTypeIdentifier other && Equals(other);

    public override int GetHashCode()
        => HashCode.Combine(Scheme, Value);

    public static bool operator ==(DocumentTypeIdentifier? left, DocumentTypeIdentifier? right)
        => Equals(left, right);

    public static bool operator !=(DocumentTypeIdentifier? left, DocumentTypeIdentifier? right)
        => !Equals(left, right);
}
