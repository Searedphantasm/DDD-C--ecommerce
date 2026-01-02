namespace DDD_Ecomerce.Shared;

public readonly record struct BoundedString
{
    public string Value { get; }

    public BoundedString(string value, int maxLen, string fieldName, bool allowEmpty = false)
    {
        if (value is null) 
        {
            throw new ArgumentNullException(nameof(value));
        }
        var trimmed = value.Trim();
        if (!allowEmpty && trimmed.Length == 0)
            throw new ArgumentException($"{fieldName} is required.");
        
        if (trimmed.Length > maxLen)
            throw new ArgumentException($"{fieldName} is too long (max {maxLen}).");

        Value = trimmed;
    }
    
    public override string ToString() => Value;
}