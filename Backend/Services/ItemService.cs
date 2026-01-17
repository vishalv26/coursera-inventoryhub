using InventoryHub.Backend.Models;

namespace InventoryHub.Backend.Services
{
    public class ItemService : IItemService
    {
        private readonly List<Item> _items = new();
        private int _nextId = 1;
        private readonly object _lock = new();

        public IEnumerable<Item> GetAll()
        {
            lock (_lock) { return _items.ToList(); }
        }

        public Item? Get(int id)
        {
            lock (_lock) { return _items.FirstOrDefault(i => i.Id == id); }
        }

        public Item Create(Item item)
        {
            lock (_lock)
            {
                item.Id = _nextId++;
                _items.Add(item);
                return item;
            }
        }

        public Item? Update(int id, Item item)
        {
            lock (_lock)
            {
                var existing = _items.FirstOrDefault(i => i.Id == id);
                if (existing == null) return null;
                existing.Name = item.Name;
                existing.Quantity = item.Quantity;
                existing.Description = item.Description;
                return existing;
            }
        }

        public bool Delete(int id)
        {
            lock (_lock)
            {
                var existing = _items.FirstOrDefault(i => i.Id == id);
                if (existing == null) return false;
                _items.Remove(existing);
                return true;
            }
        }
    }
}
