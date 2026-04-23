using System.Collections.Generic;
using WHMsystem.Models;
using WHMsystemDAL;

namespace WHMsystemBLL
{
    
    
    public class InventoryService
    {
        private readonly InventoryRepository _inventoryRepo = new InventoryRepository();

        public List<Inventory> GetAllItemsInAllSections()
        {
            return _inventoryRepo.GetAllItemsInAllSections();
        }
        public List<Inventory> GetItemInAllSections(int itemId)
        {
            return _inventoryRepo.GetItemInAllSections(itemId);
        }
        public List<Inventory> GetAllItemsinSection(int sectionId)
        {
            return _inventoryRepo.GetAllItemsinSection(sectionId);
        }
        public Inventory GetIteminSection(int itemId, int sectionId)
        {
            return _inventoryRepo.GetIteminSection(itemId, sectionId);
        }
        public int GetItemQuantityInSection(int ItemId, int SectionId)
        {
            return _inventoryRepo.GetItemQuantityInSection(ItemId, SectionId);
        }
        public int GetTotalQuantity(int itemId)
        {
            return _inventoryRepo.GetTotalQuantity(itemId);
        }
        public bool IsInventoryExists(int itemId, int sectionId)
        {
            return _inventoryRepo.IsInventoryExists(itemId, sectionId);
        }
        public bool UpdateQuantity(Inventory inventory)
        {
            return _inventoryRepo.UpdateQuantity(inventory);
        }
    }
}
