namespace DDD_Ecomerce.Shared;



public readonly record struct Money
{
    public uint Value { get;  } 
    public string Currency { get;  } 
    public Money(uint amount,BoundedString? currency)
    {
        if (amount == 0)  throw new ArgumentOutOfRangeException(nameof(amount));
        Value = amount;
        var defaultCurrency = currency ?? new BoundedString("TOMAN", 10, "currency");
        Currency = defaultCurrency.Value switch
        {
            "TOMAN" => "toman",
            "IRR"   => "IRR",
            _       => throw new ArgumentOutOfRangeException(nameof(currency))
        };
    }
}