using ConsoleApp29;

Item sword = new Item("Sword", "Weapon", 150);
Item potion = new Item("Potion", "Consumable", 50);
Item stone = new Item("Magic Stone", "Artifact", 200);

Item[] itemsArray = { sword, potion, stone };
Inventory inv = new Inventory(itemsArray);

inv[1].Use();
Console.WriteLine($"{inv[2].Name} rare item-dir? {inv[2].IsRare()}");
GameStats.ShowStats();

object boxedItem = sword; 
Item unboxedItem = (Item)boxedItem;
Console.WriteLine($"\nUnboxed Item: {unboxedItem.Name}");
IUsable usableItem = stone;
usableItem.Use();
ITradable tradableItem = potion;
tradableItem.Trade();
Console.ReadLine();