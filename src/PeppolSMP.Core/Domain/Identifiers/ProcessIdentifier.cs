namespace PeppolSMP.Core.Domain.Identifiers;

/// <summary>
/// Represents a process identifier in the Peppol network.
/// Identifies the business process context (e.g., BIS Billing 3.0)
/// </summary>
public sealed class ProcessIdentifier : IEquatable<ProcessIdentifier>
{
    /// <summary>
    /// The default Peppol process identifier scheme
    /// </summary>
    public const string DefaultScheme = "cenbii-procid-ubl";

    /// <summary>
    /// The identifier scheme
    /// </summary>
    public string Scheme { get; }

    /// <summary>
    /// The identifier value (e.g., "urn:fdc:peppol.eu:2017:poacc:billing:01:1.0")
    /// </summary>
    public string Value { get; }

    public ProcessIdentifier(string scheme, string value)
    {
        Scheme = scheme ?? throw new ArgumentNullException(nameof(scheme));
        Value = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Creates a process identifier using the default scheme
    /// </summary>
    public static ProcessIdentifier CreateWithDefaultScheme(string value)
        => new(DefaultScheme, value);

    /// <summary>
    /// Parses a URI-encoded process identifier
    /// </summary>
    public static ProcessIdentifier Parse(string uriEncoded)
    {
        if (string.IsNullOrWhiteSpace(uriEncoded))
            throw new ArgumentException("Process identifier cannot be null or empty", nameof(uriEncoded));

        var decoded = Uri.UnescapeDataString(uriEncoded);
        var separatorIndex = decoded.IndexOf("::", StringComparison.Ordinal);

        if (separatorIndex < 0)
            throw new FormatException($"Invalid process identifier format: {uriEncoded}. Expected format: scheme::value");

        var scheme = decoded[..separatorIndex];
        var value = decoded[(separatorIndex + 2)..];

        return new ProcessIdentifier(scheme, value);
    }

    /// <summary>
    /// Returns the URI-encoded representation of this identifier
    /// </summary>
    public string ToUriEncoded()
        => Uri.EscapeDataString($"{Scheme}::{Value}");

    public override string ToString()
        => $"{Scheme}::{Value}";

    public bool Equals(ProcessIdentifier? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Scheme == other.Scheme && Value == other.Value;
    }

    public override bool Equals(object? obj)
        => obj is ProcessIdentifier other && Equals(other);

    public override int GetHashCode()
        => HashCode.Combine(Scheme, Value);

    public static bool operator ==(ProcessIdentifier? left, ProcessIdentifier? right)
        => Equals(left, right);

    public static bool operator !=(ProcessIdentifier? left, ProcessIdentifier? right)
        => !Equals(left, right);
}
