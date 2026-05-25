using System.Collections.Generic;
using WHMsystem.Models;
using WHMsystemDAL;


namespace WHMsystemBLL
{
    public class ItemService
    {
        private readonly ItemRepository _itemsRepo;

        public ItemService()
        {
            _itemsRepo = new ItemRepository();
        }

        public List<Item> GetAllItems()
        {
            return _itemsRepo.GetAllItems();
        }

        // Get a Items by its id
        public Item GetItemById(int id)
        {
            return _itemsRepo.GetItemById(id);
        }

        // Create a new Items
        public bool AddNewItem(Item Items)
        {
            return _itemsRepo.AddNewItem(Items);
        }

        // Update an existing Items
        public bool UpdateItem(Item Items)
        {
            return _itemsRepo.UpdateItem(Items);
        }

        // Delete a Items by id
        public bool DeleteItem(int id)
        {
            return _itemsRepo.DeleteItem(id);
        }
    }
}
