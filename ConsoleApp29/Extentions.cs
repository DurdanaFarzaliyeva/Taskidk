namespace ConsoleApp29;

internal static class Extentions
{
    public static bool IsRare(this Item item)
    {
        return item.Value > 100;
    }
}
