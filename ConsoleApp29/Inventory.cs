namespace ConsoleApp29;

internal class Inventory
{
    private Item[] items;
    public Inventory(Item[] items)
    {
        this.items = items;
    }

    public Item this[int index]
    {
        get { return items[index]; }
        set { items[index] = value; }
    }

    public int Count => items.Length;

    public void ShowAll()
    {
        Console.WriteLine();
        foreach (var item in items)
        {
            Console.WriteLine(item);
        }
    }
}
