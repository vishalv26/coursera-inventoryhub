using InventoryHub.Backend.Models;

namespace InventoryHub.Backend.Services
{
    public interface IItemService
    {
        IEnumerable<Item> GetAll();
        Item? Get(int id);
        Item Create(Item item);
        Item? Update(int id, Item item);
        bool Delete(int id);
    }
}
