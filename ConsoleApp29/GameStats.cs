namespace ConsoleApp29;

internal class GameStats
{
    private static Item[] items = new Item[100];
    private static int count = 0;

    public static void RegisterItem(Item item)
    {
        if (count < items.Length)
        {
            items[count++] = item;
        }
    }

    public static int TotalItems => count;

    public static void ShowAllItems()
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(items[i]);
        }
    }

    public static double AverageValue()
    {
        if (count == 0) return 0;
        double sum = 0;
        for (int i = 0; i < count; i++)
            sum += items[i].Value;
        return sum / count;
    }

    public static void ShowStats()
    {
        Console.WriteLine();
        Console.WriteLine($"Total Items: {TotalItems}");
        Console.WriteLine($"Average Value: {AverageValue():F2}");
        ShowAllItems();
    }
}
