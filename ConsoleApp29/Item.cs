namespace ConsoleApp29;

internal struct Item :IUsable, ITradable
{
    public string Name { get; set; }
    public string Type { get; set; }
    public int Value { get; set; }
    public bool IsUsed { get; set; }

    public Item(string name, string type, int value)
    {
        Name = name;
        Type = type;
        Value = value;
        IsUsed = false;
        GameStats.RegisterItem(this);
    }

    public void Use()
    {
        if (!IsUsed)
        {
            IsUsed = true;
            Console.WriteLine($"{Name} used.");
        }
        else
        {
            Console.WriteLine($"{Name} already used!");
        }
    }

    public void Trade()
    {
        Console.WriteLine($"{Name}  Value: {Value}");
    }

    public override string ToString()
    {
        return $"Item: {Name}, Type: {Type}, Value: {Value}, Used: {IsUsed}";
    }
}
