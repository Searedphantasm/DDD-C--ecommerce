namespace DDD_Ecomerce.Shared;

public readonly record struct Slug
{
    public string Value { get; }
    public Slug(string raw)
    {
        if (raw is null) throw new ArgumentNullException(nameof(raw));

        var normalized = Normalize(raw);
        if (normalized.Length == 0)
            throw new ArgumentException("Slug cannot be empty.", nameof(raw));

        Value = normalized;
    }

    private static string Normalize(string input)
    {
        return input
            .Trim()
            .ToLowerInvariant()
            .Replace(' ', '-');
    }

    public override string ToString() => Value;

    public static implicit operator string(Slug slug) => slug.Value;
}