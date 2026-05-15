using System;

namespace THE_CORE.Models
{
    public class Storage<T>
    {
        private readonly List<T> _items = new();
        private readonly string _storageName;

        public Storage(string storageName)
        {
            _storageName = storageName;
        }

        public void AddItem(T item)
        {
            _items.Add(item);

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"[STORAGE {_storageName}]: " +
                $"Added a new object of type {typeof(T).Name}");
            Console.ResetColor();
        }

        public int GetItemCount() => _items.Count;

        public void ShowInventory()
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine($"[STORAGE {_storageName}]: " +
                $"Inventory contains {_items.Count} items");
            Console.ResetColor();
        }
    }
}
