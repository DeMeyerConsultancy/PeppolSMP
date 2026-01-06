namespace PeppolSMP.Lookup.Identifiers;

/// <summary>
/// Base interface for all Peppol identifiers.
/// Port of com.helger.peppolid.IIdentifier from peppol-commons.
/// </summary>
public interface IIdentifier
{
    /// <summary>
    /// The scheme used. Never null.
    /// </summary>
    string Scheme { get; }

    /// <summary>
    /// The identifier value, dependent on the scheme. Never null.
    /// </summary>
    string Value { get; }

    /// <summary>
    /// Returns the URI encoded representation (scheme::value)
    /// </summary>
    string GetURIEncoded() => $"{Scheme}::{Value}";

    /// <summary>
    /// Returns the URI percent encoded representation
    /// </summary>
    string GetURIPercentEncoded() => Uri.EscapeDataString(GetURIEncoded());

    /// <summary>
    /// Check if the scheme matches
    /// </summary>
    bool HasScheme(string scheme) =>
        string.Equals(Scheme, scheme, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Check if the value matches
    /// </summary>
    bool HasValue(string value) =>
        string.Equals(Value, value, StringComparison.OrdinalIgnoreCase);
}
