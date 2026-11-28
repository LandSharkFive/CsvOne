namespace CsvOne
{
    public class TestOne
    {
        public void Run()
        {
            const string filePath = "Items.csv";

            List<Item> items = new List<Item>();

            // 1. Read CSV into memory.

            items = ItemStore.Load(filePath);
            Console.WriteLine($"Loaded {items.Count} items");

            // 2. CRUD operations.

            // INSERT
            items.Add(new Item(Id: 4, Name: "Toolbox", Quantity: 15, Price: 29.99m));

            // FIND
            Item? found = items.Find(x => x.Id == 2);
            if (found is null)
            {
                Console.WriteLine("ID 2 not found.");
            }
            else
            {
                Console.WriteLine($"Found ID 2: {found.Name} (Qty: {found.Quantity}, Price: {found.Price})");
            }

            // UPDATE
            int updateIndex = items.FindIndex(x => x.Id == 1);
            if (updateIndex >= 0)
            {
                Item current = items[updateIndex];
                items[updateIndex] = current with { Quantity = current.Quantity + 5, Price = 12.50m };
            }

            // DELETE
            int removedCount = items.RemoveAll(x => x.Id == 3);
            Console.WriteLine($"Deleted {removedCount} row(s) with ID 3.");

            // 3. Write back to CSV file.
            ItemStore.Save(filePath, items);
            Console.WriteLine($"Saved {items.Count} item(s) to {filePath}.");
        }


    }
}
